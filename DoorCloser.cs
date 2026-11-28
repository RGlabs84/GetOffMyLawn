using System.Collections.Generic;
using UnityEngine;

namespace GetOffMyLawn
{
    /// <summary>
    /// Closes doors and gates left open. A door's whole state is one int on its ZDO (ZDOVars.s_state: 0
    /// closed, 1/-1 open either way) and the client-side Door polls its ZDO's DataRevision five times a
    /// second and re-applies the state to its animator, so a server write of 0 - delivered through
    /// <see cref="OwnershipHold"/> so it cannot lose a race against a player using the door at the same
    /// moment - closes the door on every client with nothing installed on their side.
    /// </summary>
    internal sealed class DoorCloser
    {
        private readonly Dictionary<ZDOID, float> _openSince = new Dictionary<ZDOID, float>();
        private readonly HashSet<ZDOID> _seen = new HashSet<ZDOID>();
        private readonly List<ZDOID> _prune = new List<ZDOID>();
        private readonly PrefabNameFilter _excluded = new PrefabNameFilter("ExcludedDoorPrefabs");

        public int Closed { get; private set; }

        public void ResetCounters()
        {
            Closed = 0;
        }

        public void Reset()
        {
            _openSince.Clear();
            ResetCounters();
        }

        public void Process(List<WardZone> wards, List<ZDO> doors, List<Vector3> players, PrefabCatalog catalog, float now)
        {
            _seen.Clear();
            _excluded.Refresh(GomlConfig.ExcludedDoorPrefabs.Value, catalog);
            float delay = GomlConfig.AutoCloseDelay.Value;
            float clearance = GomlConfig.PlayerClearance.Value;
            float clearanceSqr = clearance * clearance;
            bool onlyInsideWards = GomlConfig.AutoCloseOnlyInsideWards.Value;
            float handBack = GomlConfig.HandBackDelay.Value;

            foreach (ZDO zdo in doors)
            {
                ZDOID id = zdo.m_uid;
                if (OwnershipHold.IsHeld(id) || _excluded.Contains(zdo.GetPrefab()))
                {
                    continue;
                }
                if (zdo.GetInt(ZDOVars.s_state) == 0)
                {
                    _openSince.Remove(id);
                    continue;
                }
                Vector3 position = zdo.GetPosition();
                if (onlyInsideWards && WardEnforcer.FindContainingWard(wards, position) < 0)
                {
                    _openSince.Remove(id);
                    continue;
                }
                _seen.Add(id);
                if (!_openSince.TryGetValue(id, out float since))
                {
                    _openSince[id] = now;
                    continue;
                }
                if (now - since < delay)
                {
                    continue;
                }
                if (clearance > 0f && PlayerWithin(players, position, clearanceSqr))
                {
                    continue; // keep counting; it closes the moment they step away
                }
                Close(zdo, now, handBack);
                _openSince.Remove(id);
                Closed++;
                string name = catalog.TryGet(zdo.GetPrefab(), out PrefabCatalog.Entry entry) ? entry.Name : zdo.GetPrefab().ToString();
                Log.Info($"auto-closed {name} at ({position.x:0.#}, {position.y:0.#}, {position.z:0.#}) after {now - since:0}s open.");
            }

            // Doors that dropped out of the scan (their player left, or the ward was switched off) restart their timer next time.
            _prune.Clear();
            foreach (KeyValuePair<ZDOID, float> pair in _openSince)
            {
                if (!_seen.Contains(pair.Key))
                {
                    _prune.Add(pair.Key);
                }
            }
            foreach (ZDOID id in _prune)
            {
                _openSince.Remove(id);
            }
        }

        private static bool PlayerWithin(List<Vector3> players, Vector3 position, float radiusSqr)
        {
            foreach (Vector3 player in players)
            {
                if ((player - position).sqrMagnitude <= radiusSqr)
                {
                    return true;
                }
            }
            return false;
        }

        private static void Close(ZDO zdo, float now, float handBack)
        {
            if (!zdo.IsOwner())
            {
                OwnershipHold.Claim(zdo, now, handBack);
            }
            zdo.Set(ZDOVars.s_state, 0);
        }
    }
}
