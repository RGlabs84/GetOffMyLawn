using System.Collections.Generic;
using UnityEngine;

namespace GetOffMyLawn
{
    /// <summary>
    /// 0.3.4: when a player who is neither a ward's builder nor on its permitted list walks into it, the ward's owner gets an
    /// in-game whisper (and the ward flashes). Everything is read from ZDOs: the ward's builder is its s_creator, its
    /// permitted list is s_permitted + "pu_id"+i (PrivateArea.SetPermittedPlayers, 1.0.31), the walker's id and name are on
    /// their character ZDO.
    ///
    /// The whisper is vanilla's own "ChatMessage" routed RPC (Chat.RPC_ChatMessage, Talker.Type.Whisper). The receiving
    /// client prints a line only when the sender is a VALID platform user it can find in its player list, and skips the
    /// permission check when the sender is itself (RelationsManager.CheckPermissionAsync, Terminal.AddString). So the
    /// notice is sent under the owner's OWN platform id, taken from vanilla's server-side player list (ZNet.m_players, built
    /// by the server the same way the client builds its own). A made-up "server" user (PlatformUserID("0")) is invalid and
    /// silently never shows. The line reads "OwnerName: ..." in the soft whisper colour; vanilla lower-cases whispers.
    /// </summary>
    internal sealed class TrespassNotice
    {
        private readonly HashSet<long> _insideNow = new HashSet<long>();
        private HashSet<long> _insideLast = new HashSet<long>();
        private readonly Dictionary<long, float> _lastNotice = new Dictionary<long, float>();
        private readonly List<Visitor> _visitors = new List<Visitor>();

        public int Notices { get; private set; }

        private struct Visitor
        {
            public long PlayerId;
            public string Name;
            public Vector3 Position;
            public long PeerUid;
            public ZDOID Character;
        }

        public void ResetCounters() => Notices = 0;

        public void Reset()
        {
            _insideNow.Clear();
            _insideLast.Clear();
            _lastNotice.Clear();
        }

        public void Process(List<WardZone> wards, float now, WardShield shield)
        {
            ZNet net = ZNet.instance;
            ZDOMan man = ZDOMan.instance;
            if (net == null || man == null)
            {
                return;
            }
            CollectVisitors(net, man);
            _insideNow.Clear();
            foreach (WardZone ward in wards)
            {
                ZDO wardZdo = man.GetZDO(ward.Id);
                if (wardZdo == null || !wardZdo.IsValid())
                {
                    continue;
                }
                long owner = wardZdo.GetLong(ZDOVars.s_creator, 0L);
                if (owner == 0L)
                {
                    continue;
                }
                foreach (Visitor v in _visitors)
                {
                    if (v.PlayerId == owner || !WardEnforcer.InsideWard(ward, v.Position) || IsPermitted(wardZdo, v.PlayerId))
                    {
                        continue;
                    }
                    long key = ward.Id.GetHashCode() * 397L ^ v.PlayerId;
                    _insideNow.Add(key);
                    if (_insideLast.Contains(key))
                    {
                        continue; // still inside: told once per visit
                    }
                    if (_lastNotice.TryGetValue(key, out float last) && now - last < GomlConfig.TrespassCooldownSeconds.Value)
                    {
                        continue;
                    }
                    _lastNotice[key] = now;
                    if (GomlConfig.TrespassFlashShield.Value)
                    {
                        shield.Flash(ward.Id, now);
                    }
                    if (Whisper(net, man, owner, v, ward))
                    {
                        Notices++;
                    }
                }
            }
            HashSet<long> swap = _insideLast;
            _insideLast = new HashSet<long>(_insideNow);
            swap.Clear();
        }

        private void CollectVisitors(ZNet net, ZDOMan man)
        {
            _visitors.Clear();
            foreach (ZNetPeer peer in net.GetPeers())
            {
                if (peer == null || !peer.IsReady() || peer.m_characterID.IsNone())
                {
                    continue;
                }
                ZDO character = man.GetZDO(peer.m_characterID);
                if (character == null || !character.IsValid())
                {
                    continue;
                }
                long id = character.GetLong(ZDOVars.s_playerID, 0L);
                if (id == 0L)
                {
                    continue;
                }
                _visitors.Add(new Visitor
                {
                    PlayerId = id,
                    Name = character.GetString(ZDOVars.s_playerName, peer.m_playerName ?? "someone"),
                    Position = character.GetPosition(),
                    PeerUid = peer.m_uid,
                    Character = peer.m_characterID,
                });
            }
        }

        private static bool IsPermitted(ZDO ward, long playerId)
        {
            int count = ward.GetInt(ZDOVars.s_permitted, 0);
            for (int i = 0; i < count; i++)
            {
                if (ward.GetLong("pu_id" + i, 0L) == playerId)
                {
                    return true;
                }
            }
            return false;
        }

        private bool Whisper(ZNet net, ZDOMan man, long ownerId, Visitor intruder, WardZone ward)
        {
            // The owner must be online: their peer, and their entry in vanilla's own player list for the platform id.
            Visitor? owner = null;
            foreach (Visitor v in _visitors)
            {
                if (v.PlayerId == ownerId)
                {
                    owner = v;
                    break;
                }
            }
            if (!owner.HasValue || ZRoutedRpc.instance == null)
            {
                Log.Info($"{intruder.Name} walked into a ward at {(int)ward.Center.x}, {(int)ward.Center.z} whose owner is offline.");
                return false;
            }
            UserInfo? sender = null;
            foreach (ZNet.PlayerInfo info in net.GetPlayerList())
            {
                if (info.m_characterID == owner.Value.Character && info.m_userInfo.m_id.IsValid)
                {
                    sender = new UserInfo { Name = info.m_name, UserId = info.m_userInfo.m_id };
                    break;
                }
            }
            if (sender == null)
            {
                Log.Warn($"trespass notice for {owner.Value.Name}: no platform id in the player list yet; not sent.");
                return false;
            }
            string text = $"[ward] {intruder.Name} walked onto your lawn at {(int)ward.Center.x}, {(int)ward.Center.z}";
            ZRoutedRpc.instance.InvokeRoutedRPC(owner.Value.PeerUid, "ChatMessage",
                ward.Center + Vector3.up * 2f, (int)Talker.Type.Whisper, sender, text);
            Log.Info($"trespass: {intruder.Name} walked into {owner.Value.Name}'s ward at {(int)ward.Center.x}, {(int)ward.Center.z}; whispered to the owner.");
            return true;
        }
    }
}
