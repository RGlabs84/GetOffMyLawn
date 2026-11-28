using System.Collections.Generic;
using UnityEngine;

namespace GetOffMyLawn
{
    /// <summary>An enabled player ward as seen in one scan: where it is and how far it reaches.</summary>
    internal readonly struct WardZone
    {
        public readonly Vector3 Center;
        public readonly float Radius;
        public readonly string Name;
        public readonly ZDOID Id;

        public WardZone(Vector3 center, float radius, string name, ZDOID id)
        {
            Center = center;
            Radius = radius;
            Name = name;
            Id = id;
        }
    }

    /// <summary>
    /// The per-tick scan. Everything is read from ZDOMan's own sector table around each connected player's
    /// character ZDO - never from instances, which a dedicated server does not have, and never from
    /// Player.GetAllPlayers(), which is always empty there. One pass over the sectors each player's client
    /// is simulating classifies every ZDO by prefab into active ward / closable door / creature, then the
    /// two features run over those lists.
    /// </summary>
    internal sealed class WardEnforcer
    {
        private const float SummaryInterval = 300f;

        private readonly PrefabCatalog _catalog = new PrefabCatalog();
        private readonly CreatureBlocker _creatures = new CreatureBlocker();
        private readonly DoorCloser _doors = new DoorCloser();
        private readonly WardShield _shield = new WardShield();
        private readonly TrespassNotice _trespass = new TrespassNotice();

        /// <summary>The live enforcer, for the spawn guard (a Harmony hook with no instance of its own).</summary>
        internal static WardEnforcer? Current { get; private set; }
        internal PrefabCatalog Catalog => _catalog;
        internal CreatureBlocker Creatures => _creatures;
        internal WardShield Shield => _shield;
        /// <summary>The active wards of the last scan (including the wider ward ring).</summary>
        internal List<WardZone> Wards => _wards;

        /// <summary>
        /// 0.3.4: wards are also collected from one sector ring beyond what players simulate. A ward centred just outside a
        /// player's 5x5 block still reaches up to its radius into it, and through 0.3.3 creatures in that strip walked in
        /// unbounced. Wards hardly move, so the wider ring is read every WideWardSeconds and cached as ZDOIDs (ZDO objects
        /// are pooled and can be recycled), then re-resolved every scan for position and the switched-on flag.
        /// </summary>
        private const float WideWardSeconds = 2f;
        private float _wideWardTimer = WideWardSeconds;
        private readonly HashSet<ZDOID> _wideWards = new HashSet<ZDOID>();
        private readonly List<ZDO> _wideBuffer = new List<ZDO>();

        /// <summary>Solid objects (pieces, trees, logs, rocks) of the last scan on a 4 m grid, for the exit check (0.3.4).</summary>
        internal readonly SolidGrid Solids = new SolidGrid();

        private ZNetScene? _catalogScene;
        private float _scanTimer;
        private float _summaryTimer;

        private readonly List<ZDO> _sector = new List<ZDO>();
        private readonly HashSet<int> _zones = new HashSet<int>();
        private readonly HashSet<ZDOID> _seen = new HashSet<ZDOID>();
        private readonly List<WardZone> _wards = new List<WardZone>();
        private readonly List<ZDO> _creatureZdos = new List<ZDO>();
        private readonly List<ZDO> _doorZdos = new List<ZDO>();
        private readonly List<Vector3> _players = new List<Vector3>();

        public WardEnforcer()
        {
            Current = this;
        }

        public void Tick(float dt)
        {
            ZNet net = ZNet.instance;
            ZNetScene scene = ZNetScene.instance;
            if (net == null || scene == null || ZDOMan.instance == null || ZoneSystem.instance == null)
            {
                if (_catalogScene != null)
                {
                    Reset();
                }
                return;
            }
            if (!net.IsServer())
            {
                return; // a client with the mod installed by mistake does nothing at all
            }
            if (!ReferenceEquals(_catalogScene, scene))
            {
                Reset();
                _catalog.Build(scene);
                _catalogScene = scene;
            }

            float now = Time.time;
            OwnershipHold.Update(now);

            if (!GomlConfig.Enabled.Value)
            {
                return;
            }

            _scanTimer += dt;
            if (_scanTimer >= Mathf.Max(0.1f, GomlConfig.ScanInterval.Value))
            {
                _scanTimer = 0f;
                Scan(net, now);
            }

            _summaryTimer += dt;
            if (_summaryTimer >= SummaryInterval)
            {
                _summaryTimer = 0f;
                if (_creatures.Bounced + _creatures.Despawned + _creatures.SpawnsPrevented + _doors.Closed + _trespass.Notices > 0)
                {
                    Log.Always($"last {SummaryInterval / 60f:0} min: {_creatures.Bounced} creature bounce(s), {_creatures.Despawned} despawn(s), {_creatures.SpawnsPrevented} spawn(s) stopped, {_doors.Closed} door(s) auto-closed, {_trespass.Notices} trespass notice(s).");
                }
                _trespass.ResetCounters();
                _creatures.ResetCounters();
                _doors.ResetCounters();
            }
        }

        private void AddWideWards(ZDOMan man, int near, float now)
        {
            _wideWardTimer += GomlConfig.ScanInterval.Value;
            if (_wideWardTimer >= WideWardSeconds)
            {
                _wideWardTimer = 0f;
                _wideWards.Clear();
                var wide = new SimulationDistance(near + 1, 0, classic: true);
                _zones.Clear();
                foreach (Vector3 playerPos in _players)
                {
                    Vector2s zone = ZoneSystem.GetZone(playerPos);
                    if (!_zones.Add((zone.x << 16) | (zone.y & 0xFFFF)))
                    {
                        continue;
                    }
                    _wideBuffer.Clear();
                    man.FindSectorObjects(zone, wide, _wideBuffer);
                    foreach (ZDO zdo in _wideBuffer)
                    {
                        if (zdo != null && _catalog.TryGet(zdo.GetPrefab(), out PrefabCatalog.Entry e) && e.Kind == PrefabCatalog.Kind.Ward)
                        {
                            _wideWards.Add(zdo.m_uid);
                        }
                    }
                }
                _wideBuffer.Clear();
            }
            foreach (ZDOID id in _wideWards)
            {
                if (_seen.Contains(id))
                {
                    continue; // already found by the near scan
                }
                ZDO zdo = man.GetZDO(id);
                if (zdo == null || !zdo.IsValid() || !zdo.GetBool(ZDOVars.s_enabled)
                    || !_catalog.TryGet(zdo.GetPrefab(), out PrefabCatalog.Entry entry) || entry.Kind != PrefabCatalog.Kind.Ward)
                {
                    continue;
                }
                float radius = GomlConfig.WardRadius.Value > 0f ? GomlConfig.WardRadius.Value : entry.WardRadius;
                _wards.Add(new WardZone(zdo.GetPosition(), radius, entry.Name, zdo.m_uid));
            }
        }

        private void Reset()
        {
            _catalogScene = null;
            OwnershipHold.Clear();
            _creatures.Reset();
            _doors.Reset();
            _shield.Reset();
            _trespass.Reset();
            _wideWards.Clear();
            _wards.Clear();
            Solids.Clear();
            _scanTimer = 0f;
        }

        private void Scan(ZNet net, float now)
        {
            _players.Clear();
            foreach (ZDO character in net.GetAllCharacterZDOS())
            {
                if (character != null && character.IsValid())
                {
                    _players.Add(character.GetPosition());
                }
            }
            if (_players.Count == 0)
            {
                return; // nothing is simulated anywhere without a player, so nothing can walk into a ward
            }

            bool wantCreatures = GomlConfig.CreatureBlockingEnabled.Value;
            bool wantDoors = GomlConfig.AutoCloseEnabled.Value;
            bool wantShield = GomlConfig.ShieldEnabled.Value && GomlConfig.AlwaysVisible.Value;
            bool wantTrespass = GomlConfig.TrespassEnabled.Value;
            bool wantNoSpawn = GomlConfig.CreatureBlockingEnabled.Value && GomlConfig.NoSpawnInsideWards.Value;
            if (!wantCreatures && !wantDoors && !wantShield && !wantTrespass && !wantNoSpawn)
            {
                _wards.Clear();
                return;
            }

            _zones.Clear();
            _seen.Clear();
            _wards.Clear();
            _creatureZdos.Clear();
            _doorZdos.Clear();
            Solids.Clear();

            // The same sectors each client simulates: everything a player's machine could be moving.
            int near = Mathf.Clamp(net.GetSyncedSimulationDistance().NearSimulationDistance, 1, 3);
            var distance = new SimulationDistance(near, 0, classic: true);
            ZDOMan man = ZDOMan.instance;

            foreach (Vector3 playerPos in _players)
            {
                Vector2s zone = ZoneSystem.GetZone(playerPos);
                if (!_zones.Add((zone.x << 16) | (zone.y & 0xFFFF)))
                {
                    continue; // several players in one zone share a scan
                }
                _sector.Clear();
                man.FindSectorObjects(zone, distance, _sector);
                foreach (ZDO zdo in _sector)
                {
                    if (zdo == null || !zdo.IsValid())
                    {
                        continue;
                    }
                    if (!_catalog.TryGet(zdo.GetPrefab(), out PrefabCatalog.Entry entry))
                    {
                        continue;
                    }
                    if (!_seen.Add(zdo.m_uid))
                    {
                        continue; // overlapping player areas
                    }
                    switch (entry.Kind)
                    {
                        case PrefabCatalog.Kind.Ward:
                            if (zdo.GetBool(ZDOVars.s_enabled))
                            {
                                float radius = GomlConfig.WardRadius.Value > 0f ? GomlConfig.WardRadius.Value : entry.WardRadius;
                                _wards.Add(new WardZone(zdo.GetPosition(), radius, entry.Name, zdo.m_uid));
                            }
                            break;
                        case PrefabCatalog.Kind.Door:
                            if (wantDoors && entry.DoorClosable)
                            {
                                _doorZdos.Add(zdo);
                            }
                            break;
                        case PrefabCatalog.Kind.Solid:
                            if (wantCreatures)
                            {
                                Solids.Add(zdo.GetPosition());
                            }
                            break;
                        default:
                            if (wantCreatures)
                            {
                                _creatureZdos.Add(zdo);
                            }
                            break;
                    }
                }
            }

            AddWideWards(man, near, now);

            if (_wards.Count > 0)
            {
                _shield.UpdateActiveWards(_wards, now);
            }
            if (wantTrespass)
            {
                _trespass.Process(_wards, now, _shield);
            }

            if (wantCreatures && _wards.Count > 0 && _creatureZdos.Count > 0)
            {
                _creatures.Process(_wards, _creatureZdos, _catalog, now, _shield);
            }
            if (wantDoors && _doorZdos.Count > 0)
            {
                _doors.Process(_wards, _doorZdos, _players, _catalog, now);
            }
        }

        /// <summary>
        /// Vanilla's PrivateArea.IsInside is a pure horizontal test against m_radius; this adds the configured
        /// bonus and an optional vertical band so a ward does not police a cave far below it.
        /// </summary>
        public static bool InsideWard(in WardZone ward, Vector3 point)
        {
            float dx = point.x - ward.Center.x;
            float dz = point.z - ward.Center.z;
            float reach = ward.Radius + GomlConfig.RadiusBonus.Value;
            if (dx * dx + dz * dz >= reach * reach)
            {
                return false;
            }
            float band = GomlConfig.MaxVerticalDistance.Value;
            return band <= 0f || Mathf.Abs(point.y - ward.Center.y) <= band;
        }

        public static int FindContainingWard(List<WardZone> wards, Vector3 point)
        {
            for (int i = 0; i < wards.Count; i++)
            {
                if (InsideWard(wards[i], point))
                {
                    return i;
                }
            }
            return -1;
        }
    }
}
