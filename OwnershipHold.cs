using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace GetOffMyLawn
{
    /// <summary>
    /// The one mechanism that lets a dedicated server move or change something a client is simulating.
    ///
    /// Nothing near a player is instantiated on a dedicated server (Game.FixedUpdate pins the reference
    /// position at (1e6, 0, 1e6)), so a creature or door exists here only as a ZDO owned by some client.
    /// Writing to that ZDO naively does not work, for two reasons read straight from vanilla ZDOMan.RPC_ZDOData
    /// and ZSyncTransform:
    ///
    ///  1. Revision race. The owner discards any incoming update whose DataRevision is not above its own,
    ///     and a moving creature's owner bumps DataRevision several times per physics tick. The server's
    ///     copy always lags the owner by at least one send interval, so a plain server write arrives stale
    ///     and is dropped. Worse, the client's in-flight updates (which still say "I own this") arrive at
    ///     the server AFTER the server's claim, carry a higher DataRevision, and RPC_ZDOData applies them
    ///     unconditionally - reverting the owner field on the server while the client has already accepted
    ///     the server's claim. Result: the client stops simulating (not owner), the server thinks the client
    ///     owns it, and the creature stands as a statue until the sweep next reassigns it.
    ///     Fix: after claiming, jump the server copy's DataRevision by <see cref="RevisionJump"/>. Every
    ///     in-flight client packet is now below it and is ignored by the server (its owner-revision is also
    ///     older, so not even the owner branch applies), while every peer accepts the server's write because
    ///     it is above anything they have seen. Revisions are only ever compared for ordering, never
    ///     persisted, so the jump is free.
    ///
    ///  2. The owner must SEE the non-owner phase. ZSyncTransform only moves an owner's instance to the ZDO
    ///     position on the frame it becomes owner again (the "just became owner" snap in OwnerSync); a
    ///     hand-back that lands in the same packet as the claim is invisible to it and the client simply
    ///     overwrites the position from its own transform next frame. So ownership is held for
    ///     OwnershipHandBackDelay seconds and returned in a later packet. Vanilla's own ReleaseNearbyZDOS
    ///     sweep (every 2s) would otherwise sometimes hand it back within the same send tick as the claim -
    ///     the server's reference position is never inside any active area, so the sweep treats a server-
    ///     owned ZDO as abandoned - which is what <see cref="SetOwnerGuard"/> blocks for held ZDOs.
    ///
    /// Held ZDOs are tracked by ZDOID and re-resolved through ZDOMan every time: ZDO objects are pooled and a
    /// destroyed one can be recycled for a different object within a frame.
    /// </summary>
    internal static class OwnershipHold
    {
        private struct Hold
        {
            public long PreviousOwner;
            public float Due;
        }

        /// <summary>
        /// Comfortably above anything the owning client can have in flight. The owner adds roughly 100-150
        /// revisions per second while a creature moves (position, velocity and rotation each tick), so this
        /// is ~30s of backlog; a link that far behind has other problems. uint wraps after 2^32, i.e. about a
        /// million jumps on one object - <see cref="RevisionCeiling"/> stops jumping before that.
        /// </summary>
        public const uint RevisionJump = 4096u;
        private const uint RevisionCeiling = uint.MaxValue - 1000000u;

        private static readonly Dictionary<ZDOID, Hold> _holds = new Dictionary<ZDOID, Hold>();
        private static readonly List<ZDOID> _due = new List<ZDOID>();
        private static bool _releasing;
        private static bool _warnedCeiling;

        public static int Count => _holds.Count;

        public static bool IsHeld(ZDOID id)
        {
            return _holds.ContainsKey(id);
        }

        /// <summary>
        /// Take ownership of a client-owned (or unowned) ZDO for this server session and make the server's
        /// copy authoritative. Call only when <c>!zdo.IsOwner()</c>; the caller then writes whatever it
        /// wants (position, state...) and this class hands ownership back after <paramref name="handBackDelay"/>.
        /// </summary>
        public static void Claim(ZDO zdo, float now, float handBackDelay)
        {
            long previous = zdo.GetOwner();
            zdo.SetOwner(ZDOMan.GetSessionID()); // OwnerRevision+1: peers apply an owner change even when they reject the data
            if (zdo.DataRevision < RevisionCeiling)
            {
                zdo.DataRevision += RevisionJump;
            }
            else if (!_warnedCeiling)
            {
                _warnedCeiling = true;
                Log.Warn($"ZDO {zdo.m_uid} has DataRevision {zdo.DataRevision}, too close to the uint ceiling to jump safely - corrections to it may lose the race against its owner until the world is reloaded.");
            }
            if (!_holds.ContainsKey(zdo.m_uid))
            {
                _holds[zdo.m_uid] = new Hold { PreviousOwner = previous, Due = now + handBackDelay };
            }
        }

        /// <summary>Hand back every hold whose delay has elapsed. Runs every frame, before any scan.</summary>
        public static void Update(float now)
        {
            if (_holds.Count == 0)
            {
                return;
            }
            _due.Clear();
            foreach (KeyValuePair<ZDOID, Hold> pair in _holds)
            {
                if (pair.Value.Due <= now)
                {
                    _due.Add(pair.Key);
                }
            }
            if (_due.Count == 0)
            {
                return;
            }

            ZDOMan man = ZDOMan.instance;
            foreach (ZDOID id in _due)
            {
                Hold hold = _holds[id];
                _holds.Remove(id);
                ZDO zdo = man?.GetZDO(id);
                if (zdo == null || !zdo.IsValid() || !zdo.IsOwner())
                {
                    continue; // destroyed meanwhile, or already taken by someone else: nothing to hand back
                }
                long target = ResolveHandBackTarget(hold.PreviousOwner, zdo.GetPosition());
                _releasing = true;
                try
                {
                    zdo.SetOwner(target);
                }
                finally
                {
                    _releasing = false;
                }
            }
        }

        public static void Forget(ZDOID id)
        {
            _holds.Remove(id);
        }

        public static void Clear()
        {
            _holds.Clear();
        }

        /// <summary>
        /// The previous owner if it is still connected and still simulating that spot, else the nearest
        /// connected peer that is, else 0 (unowned - vanilla's ReleaseNearbyZDOS sweep assigns it to whoever
        /// is nearest within 2s, which is also what happens to any creature a player walks away from).
        /// </summary>
        private static long ResolveHandBackTarget(long previous, Vector3 position)
        {
            ZNet net = ZNet.instance;
            if (net == null)
            {
                return 0L;
            }
            if (previous != 0L)
            {
                ZNetPeer prev = net.GetPeer(previous);
                if (prev != null && prev.IsReady() && ZNetScene.InActiveArea(position, prev.GetRefPos()))
                {
                    return previous;
                }
            }
            long best = 0L;
            float bestDistance = float.MaxValue;
            foreach (ZNetPeer peer in net.GetPeers())
            {
                if (peer == null || !peer.IsReady())
                {
                    continue;
                }
                Vector3 refPos = peer.GetRefPos();
                if (!ZNetScene.InActiveArea(position, refPos))
                {
                    continue;
                }
                float distance = (refPos - position).sqrMagnitude;
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = peer.m_uid;
                }
            }
            return best;
        }

        /// <summary>
        /// While a ZDO is held, nothing but this class may move its ownership away from the server. The only
        /// other server-side caller of ZDO.SetOwner is ZDOMan.ReleaseNearbyZDOS; incoming client packets go
        /// through SetOwnerInternal and are ordered out by the revision jump instead. Setting the owner TO the
        /// server session is always allowed (that is how despawns and repeat claims work).
        /// </summary>
        [HarmonyPatch(typeof(ZDO), nameof(ZDO.SetOwner))]
        internal static class SetOwnerGuard
        {
            private static bool Prefix(ZDO __instance, long uid)
            {
                if (_holds.Count == 0 || _releasing || ZDOMan.instance == null)
                {
                    return true;
                }
                if (uid == ZDOMan.GetSessionID())
                {
                    return true;
                }
                return !_holds.ContainsKey(__instance.m_uid);
            }
        }
    }

    internal static class ServerZdo
    {
        /// <summary>
        /// Vanilla's own dead-ZDO idiom (ZDOMan.RPC_ZDOData): own it, then DestroyZDO, which is a silent no-op
        /// for anything this session does not own. The routed DestroyZDO reaches every peer, and a client
        /// packet that re-creates it afterwards is caught by ZDOMan.m_deadZDOs and destroyed again.
        /// </summary>
        public static void Despawn(ZDO zdo)
        {
            OwnershipHold.Forget(zdo.m_uid);
            if (!zdo.IsOwner())
            {
                zdo.SetOwner(ZDOMan.GetSessionID());
            }
            ZDOMan.instance.DestroyZDO(zdo);
        }

        /// <summary>
        /// Only ever finds anything on a player-hosted world, where the host machine is both the server and
        /// the owner of everything near the host. A dedicated server has no instances and returns at once.
        /// A non-kinematic Rigidbody silently reverts a transform.position assignment on the next physics
        /// step (HEADLESS-AND-EMPTY-SERVER-FACTS.md #4), so the body itself is moved.
        /// </summary>
        public static void MoveLocalInstance(ZDO zdo, Vector3 target)
        {
            ZNetScene scene = ZNetScene.instance;
            if (scene == null)
            {
                return;
            }
            GameObject instance = scene.FindInstance(zdo.m_uid);
            if (instance == null)
            {
                return;
            }
            Rigidbody body = instance.GetComponent<Rigidbody>();
            if (body != null)
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
                body.position = target;
            }
            instance.transform.position = target;
            Physics.SyncTransforms();
        }
    }
}
