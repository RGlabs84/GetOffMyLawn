using System;
using System.Collections.Generic;
using UnityEngine;

namespace GetOffMyLawn
{
    /// <summary>
    /// Keeps wild creatures out of active player wards. Vanilla wards only stop other PLAYERS from building
    /// and using things; a creature walks straight through one and hits whatever it likes (the ward just
    /// flashes). There is no server-side hook into a creature's movement - BaseAI.UpdateAI returns at once
    /// on any machine that is not the owner, and the owner is always a client - so the only lever the
    /// server has is the creature's ZDO position, corrected through <see cref="OwnershipHold"/>.
    /// </summary>
    internal sealed class CreatureBlocker
    {
        private struct BounceRecord
        {
            public int Count;
            public float WindowStart;
        }

        private const int MaxExitIterations = 8;
        private const float PruneInterval = 60f;

        private readonly Dictionary<ZDOID, BounceRecord> _bounces = new Dictionary<ZDOID, BounceRecord>();
        private readonly List<ZDOID> _prune = new List<ZDOID>();
        private readonly HashSet<Character.Faction> _excludedFactions = new HashSet<Character.Faction>();
        private readonly PrefabNameFilter _excludedPrefabs = new PrefabNameFilter("ExcludedPrefabs");
        private string? _excludedFactionsRaw;
        private float _pruneTimer;

        public int Bounced { get; private set; }
        public int Despawned { get; private set; }

        public void ResetCounters()
        {
            Bounced = 0;
            SpawnsPrevented = 0;
            Despawned = 0;
        }

        public void Reset()
        {
            _bounces.Clear();
            ResetCounters();
        }

        public void Process(List<WardZone> wards, List<ZDO> creatures, PrefabCatalog catalog, float now, WardShield shield)
        {
            RefreshFilters(catalog);
            float handBack = GomlConfig.HandBackDelay.Value;
            BlockMode mode = GomlConfig.Mode.Value;

            foreach (ZDO zdo in creatures)
            {
                if (OwnershipHold.IsHeld(zdo.m_uid))
                {
                    continue; // mid-correction: the server's copy already shows it outside
                }
                Vector3 position = zdo.GetPosition();
                if (Character.InInterior(position))
                {
                    continue; // dungeon interiors live above y=3000; a ward outside must not reach in
                }
                int wardIndex = WardEnforcer.FindContainingWard(wards, position);
                if (wardIndex < 0)
                {
                    continue;
                }
                if (!catalog.TryGet(zdo.GetPrefab(), out PrefabCatalog.Entry info) || info.Kind != PrefabCatalog.Kind.Creature)
                {
                    continue;
                }
                if (!ShouldBlock(zdo, info))
                {
                    continue;
                }

                WardZone ward = wards[wardIndex];
                if (mode == BlockMode.Despawn)
                {
                    Despawn(zdo, info, ward, position, "Mode is Despawn", now, shield);
                    continue;
                }
                if (EscalationDue(zdo.m_uid, now, out int count))
                {
                    Despawn(zdo, info, ward, position, $"bounced {count} times within {GomlConfig.BounceWindowSeconds.Value:0}s", now, shield);
                    continue;
                }
                if (!TryFindExit(wards, wardIndex, position, info, out Vector3 exit))
                {
                    Despawn(zdo, info, ward, position, "no point outside the overlapping wards within reach", now, shield);
                    continue;
                }
                Bounce(zdo, info, ward, position, exit, now, handBack, shield);
            }

            _pruneTimer += GomlConfig.ScanInterval.Value;
            if (_pruneTimer >= PruneInterval)
            {
                _pruneTimer = 0f;
                PruneBounceRecords(now);
            }
        }

        public int SpawnsPrevented { get; private set; }

        /// <summary>
        /// 0.3.4: a wild creature that SPAWNS inside an active ward is removed at once, instead of being bounced out at the
        /// gate. Called by SpawnGuard for every creature ZDO a client creates; the same filters as a bounce apply, so tamed
        /// creatures (newborns and hatched chicks are tamed in the frame they are created), bosses, summons and excluded
        /// prefabs are never touched.
        /// </summary>
        public bool TryPreventSpawn(ZDO zdo, List<WardZone> wards, PrefabCatalog catalog, float now, WardShield shield)
        {
            if (wards.Count == 0 || !catalog.TryGet(zdo.GetPrefab(), out PrefabCatalog.Entry info) || info.Kind != PrefabCatalog.Kind.Creature)
            {
                return false;
            }
            Vector3 position = zdo.GetPosition();
            if (Character.InInterior(position))
            {
                return false;
            }
            int wardIndex = WardEnforcer.FindContainingWard(wards, position);
            if (wardIndex < 0)
            {
                return false;
            }
            RefreshFilters(catalog);
            if (!ShouldBlock(zdo, info))
            {
                return false;
            }
            ServerZdo.Despawn(zdo);
            SpawnsPrevented++;
            shield.Flash(wards[wardIndex].Id, now);
            Log.Info($"stopped {info.Name} spawning inside {wards[wardIndex].Name} at {Fmt(wards[wardIndex].Center)} ({Fmt(position)}).");
            return true;
        }

        private bool ShouldBlock(ZDO zdo, PrefabCatalog.Entry info)
        {
            if (_excludedFactions.Contains(info.Faction))
            {
                return false;
            }
            if (info.Boss && !GomlConfig.IncludeBosses.Value)
            {
                return false;
            }
            if (info.Animal && !GomlConfig.IncludeAnimals.Value)
            {
                return false;
            }
            if (_excludedPrefabs.Contains(zdo.GetPrefab()))
            {
                return false;
            }
            if (zdo.GetBool(ZDOVars.s_tamed))
            {
                return false;
            }
            if (info.Tameable && GomlConfig.SkipTamingInProgress.Value
                && zdo.GetFloat(ZDOVars.s_tameTimeLeft, info.TamingTime) < info.TamingTime - 0.01f)
            {
                return false; // Tameable.DecreaseRemainingTime has run on it: someone is taming it
            }
            if (!GomlConfig.IncludeEventCreatures.Value && zdo.GetBool(ZDOVars.s_eventCreature))
            {
                return false;
            }
            return true;
        }

        /// <summary>Angles tried around the ward when the straight line out is no good (0.3.4): 0, +-20, +-40 ... +-180 degrees.</summary>
        private const float ExitAngleStep = 20f;
        private const int ExitAngleSteps = 9;
        /// <summary>Clear room an exit needs from any piece, tree, log or rock pivot.</summary>
        private const float ExitSolidClearance = 2.5f;
        /// <summary>Walkers must land at least this far above the water surface; sea creatures need this much water under them.</summary>
        private const float DryMargin = 0.3f;
        private const float SeaDepth = 1.5f;

        /// <summary>
        /// Where a bounced creature goes (0.3.4). Through 0.3.3 it was always the straight line out from the ward centre, at the
        /// creature's own height, clamped only to be no lower than WorldGenerator.GetHeight - the un-blended, un-terraformed
        /// base height. On a hill or a raised base that dropped creatures from the air or buried them, and the straight line
        /// could end in the sea, in a neighbour's wall or against a rock.
        ///
        /// Now: the straight line first, then angles around the ward (+-20 degree steps); each candidate is walked out of any
        /// overlapping ward as before, then measured on the real ground (GroundProbe: the client's own heightmap recipe,
        /// terraforming included). Walkers need dry, lava-free ground clear of solids and land on it; sea creatures need
        /// water; flyers keep their height above the ground. If no angle passes, the straight-line spot is used with the
        /// height corrected, so a bounce never fails where it used to succeed.
        /// </summary>
        private bool TryFindExit(List<WardZone> wards, int wardIndex, Vector3 from, PrefabCatalog.Entry info, out Vector3 exit)
        {
            WardZone home = wards[wardIndex];
            float dx0 = from.x - home.Center.x;
            float dz0 = from.z - home.Center.z;
            float baseAngle = (dx0 * dx0 + dz0 * dz0) < 0.0025f ? UnityEngine.Random.Range(0f, 360f) : Mathf.Atan2(dz0, dx0) * Mathf.Rad2Deg;
            float reachBonus = GomlConfig.RadiusBonus.Value + GomlConfig.BounceMargin.Value;

            var probe = GroundProbe.Ready ? new GroundProbe() : null;
            float groundAtFrom = probe != null ? probe.HeightAt(from.x, from.z) : from.y;
            float water = GroundProbe.WaterLevel;
            bool haveFallback = false;
            Vector3 fallback = from;

            for (int step = 0; step < ExitAngleSteps * 2; step++)
            {
                // 0, +20, -20, +40, -40 ... +180
                int k = (step + 1) / 2;
                float angle = baseAngle + (step % 2 == 1 ? k : -k) * ExitAngleStep;
                if (step > 0 && k > ExitAngleSteps)
                {
                    break;
                }
                float rad = angle * Mathf.Deg2Rad;
                float reach = home.Radius + reachBonus;
                Vector3 point = new Vector3(home.Center.x + Mathf.Cos(rad) * reach, from.y, home.Center.z + Mathf.Sin(rad) * reach);
                if (!EscapeOtherWards(wards, ref point, reachBonus))
                {
                    continue;
                }
                if (probe == null)
                {
                    exit = ClampToBaseGround(point);
                    return true;
                }
                float ground = probe.HeightAt(point.x, point.z);
                Vector3 placed = Place(point, ground, from.y, groundAtFrom, water, info);
                if (!haveFallback)
                {
                    haveFallback = true;
                    fallback = placed;   // the straight line (or the first angle that left every ward), height corrected
                }
                if (Acceptable(placed, ground, water, info))
                {
                    exit = placed;
                    return true;
                }
            }

            exit = fallback;
            return haveFallback;
        }

        /// <summary>Walk a point out of every ward it lands in, along the line from that ward's centre (as through 0.3.3).</summary>
        private static bool EscapeOtherWards(List<WardZone> wards, ref Vector3 point, float reachBonus)
        {
            int index = WardEnforcer.FindContainingWard(wards, point);
            for (int i = 0; i < MaxExitIterations && index >= 0; i++)
            {
                WardZone ward = wards[index];
                float dx = point.x - ward.Center.x;
                float dz = point.z - ward.Center.z;
                float length = Mathf.Sqrt(dx * dx + dz * dz);
                if (length < 0.05f)
                {
                    dx = 1f;
                    dz = 0f;
                    length = 1f;
                }
                float reach = ward.Radius + reachBonus;
                point = new Vector3(ward.Center.x + dx / length * reach, point.y, ward.Center.z + dz / length * reach);
                index = WardEnforcer.FindContainingWard(wards, point);
            }
            return index < 0;
        }

        private static Vector3 Place(Vector3 point, float ground, float fromY, float groundAtFrom, float water, PrefabCatalog.Entry info)
        {
            if (info.Flying)
            {
                point.y = ground + Mathf.Max(2f, fromY - groundAtFrom);   // same height above the ground it had
            }
            else if (info.Sea)
            {
                point.y = Mathf.Max(ground + 0.5f, Mathf.Min(fromY, water));
            }
            else
            {
                point.y = Mathf.Max(ground, water - 1f) + 0.3f;   // on the ground; in shallows, near the surface
            }
            return point;
        }

        private bool Acceptable(Vector3 placed, float ground, float water, PrefabCatalog.Entry info)
        {
            if (info.Sea)
            {
                return ground < water - SeaDepth;
            }
            if (info.Flying)
            {
                return true;
            }
            if (ground < water + DryMargin || GroundProbe.IsLava(placed))
            {
                return false;
            }
            WardEnforcer? enforcer = WardEnforcer.Current;
            return enforcer == null || !enforcer.Solids.AnyNear(placed, ExitSolidClearance);
        }

        /// <summary>The 0.3.3 rule, kept for the moment before the world generator exists.</summary>
        private static Vector3 ClampToBaseGround(Vector3 point)
        {
            WorldGenerator generator = WorldGenerator.instance;
            if (generator != null)
            {
                float ground = generator.GetHeight(point.x, point.z);
                if (point.y < ground + 0.3f)
                {
                    point.y = ground + 0.3f;
                }
            }
            return point;
        }

        private void Bounce(ZDO zdo, PrefabCatalog.Entry info, in WardZone ward, Vector3 from, Vector3 to, float now, float handBack, WardShield shield)
        {
            bool local = zdo.IsOwner();
            if (local)
            {
                // Player-hosted world and the host simulates it: move the live instance, the ZDO follows from it.
                ServerZdo.MoveLocalInstance(zdo, to);
            }
            else
            {
                OwnershipHold.Claim(zdo, now, handBack);
            }
            zdo.SetPosition(to);
            zdo.Set(ZDOVars.s_velHash, Vector3.zero); // non-owners extrapolate along the last velocity; do not let it drift back in

            RecordBounce(zdo.m_uid, now);
            Bounced++;
            shield.Flash(ward.Id, now);
            Log.Info($"bounced {info.Name} lv{zdo.GetInt(ZDOVars.s_level, 1)} out of {ward.Name} at {Fmt(ward.Center)}: {Fmt(from)} -> {Fmt(to)}{(local ? " (local instance)" : $" (held {handBack:0.##}s)")}");
        }

        private void Despawn(ZDO zdo, PrefabCatalog.Entry info, in WardZone ward, Vector3 at, string reason, float now, WardShield shield)
        {
            ServerZdo.Despawn(zdo);
            _bounces.Remove(zdo.m_uid);
            Despawned++;
            shield.Flash(ward.Id, now);
            Log.Info($"despawned {info.Name} lv{zdo.GetInt(ZDOVars.s_level, 1)} inside {ward.Name} at {Fmt(at)}: {reason}.");
        }

        private bool EscalationDue(ZDOID id, float now, out int count)
        {
            count = 0;
            int limit = GomlConfig.DespawnAfterBounces.Value;
            if (limit <= 0)
            {
                return false;
            }
            if (!_bounces.TryGetValue(id, out BounceRecord record))
            {
                return false;
            }
            if (now - record.WindowStart > GomlConfig.BounceWindowSeconds.Value)
            {
                return false;
            }
            count = record.Count;
            return record.Count >= limit;
        }

        private void RecordBounce(ZDOID id, float now)
        {
            if (_bounces.TryGetValue(id, out BounceRecord record) && now - record.WindowStart <= GomlConfig.BounceWindowSeconds.Value)
            {
                record.Count++;
            }
            else
            {
                record = new BounceRecord { Count = 1, WindowStart = now };
            }
            _bounces[id] = record;
        }

        private void PruneBounceRecords(float now)
        {
            float window = GomlConfig.BounceWindowSeconds.Value;
            _prune.Clear();
            foreach (KeyValuePair<ZDOID, BounceRecord> pair in _bounces)
            {
                if (now - pair.Value.WindowStart > window)
                {
                    _prune.Add(pair.Key);
                }
            }
            foreach (ZDOID id in _prune)
            {
                _bounces.Remove(id);
            }
        }

        private void RefreshFilters(PrefabCatalog catalog)
        {
            _excludedPrefabs.Refresh(GomlConfig.ExcludedPrefabs.Value, catalog);

            string factions = GomlConfig.ExcludedFactions.Value ?? "";
            if (!string.Equals(factions, _excludedFactionsRaw, StringComparison.Ordinal))
            {
                _excludedFactionsRaw = factions;
                _excludedFactions.Clear();
                foreach (string entry in factions.Split(','))
                {
                    string trimmed = entry.Trim();
                    if (trimmed.Length == 0)
                    {
                        continue;
                    }
                    if (Enum.TryParse(trimmed, true, out Character.Faction faction))
                    {
                        _excludedFactions.Add(faction);
                    }
                    else
                    {
                        Log.Warn($"ExcludedFactions: '{trimmed}' is not a Character.Faction name and was ignored.");
                    }
                }
            }
        }

        private static string Fmt(Vector3 v)
        {
            return $"({v.x:0.#}, {v.y:0.#}, {v.z:0.#})";
        }
    }
}
