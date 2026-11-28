using System;
using System.Collections.Generic;
using UnityEngine;

namespace GetOffMyLawn
{
    /// <summary>
    /// Everything this mod needs to know about a prefab, keyed by the same hash ZNetScene keys its own
    /// prefab table on (prefab.name.GetStableHashCode(), which is also what ZDO.GetPrefab() returns).
    /// Built once per world from ZNetScene.instance.m_prefabs, so modded wards, doors and creatures are
    /// picked up as long as they carry the vanilla components. A dedicated server has every prefab loaded
    /// even though it instantiates almost none of them, and reading serialized fields (radius, faction,
    /// taming time) off a prefab asset needs no instance.
    /// </summary>
    internal sealed class PrefabCatalog
    {
        public enum Kind : byte
        {
            Ward,
            Door,
            Creature,
            /// <summary>Something a bounced creature must not be dropped into: a building piece, tree, log or rock (0.3.4).</summary>
            Solid
        }

        public sealed class Entry
        {
            public Kind Kind;
            public string Name = "";

            // Ward (PrivateArea with m_ownerFaction == Players; faction wards such as the dvergr ones stay vanilla)
            public float WardRadius;

            // Door
            public bool DoorClosable;

            // Creature (Character + BaseAI, never Player)
            public Character.Faction Faction;
            public bool Boss;
            public bool Animal;
            public bool Tameable;
            public float TamingTime;
            /// <summary>Character.m_flying: keeps its height above the ground when bounced (0.3.4).</summary>
            public bool Flying;
            /// <summary>MonsterAI.m_avoidLand (serpents): only ever bounced onto water (0.3.4).</summary>
            public bool Sea;
        }

        private readonly Dictionary<int, Entry> _entries = new Dictionary<int, Entry>();
        private readonly Dictionary<string, int> _hashByName = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        /// <summary>Bumped on every Build so cached filters keyed on prefab names can tell they are stale.</summary>
        public int Generation { get; private set; }

        public int WardCount { get; private set; }
        public int DoorCount { get; private set; }
        public int CreatureCount { get; private set; }
        public int SolidCount { get; private set; }

        public bool TryGet(int prefabHash, out Entry entry)
        {
            return _entries.TryGetValue(prefabHash, out entry);
        }

        /// <summary>Resolve a configured prefab name (any casing) to the hash ZDOs carry. False = no such ward/door/creature prefab.</summary>
        public bool TryResolve(string prefabName, out int prefabHash)
        {
            return _hashByName.TryGetValue(prefabName, out prefabHash);
        }

        public void Build(ZNetScene scene)
        {
            _entries.Clear();
            _hashByName.Clear();
            Generation++;
            WardCount = 0;
            DoorCount = 0;
            CreatureCount = 0;
            SolidCount = 0;

            var wardNames = new List<string>();
            var doorNames = new List<string>();
            var creatureNames = new List<string>();
            foreach (GameObject prefab in scene.m_prefabs)
            {
                if (prefab == null)
                {
                    continue;
                }
                Entry? entry = Classify(prefab);
                if (entry == null)
                {
                    continue;
                }
                int hash = prefab.name.GetStableHashCode();
                _entries[hash] = entry;
                _hashByName[prefab.name] = hash;
                switch (entry.Kind)
                {
                    case Kind.Ward:
                        WardCount++;
                        wardNames.Add($"{entry.Name} (r={entry.WardRadius:0.#}m)");
                        break;
                    case Kind.Solid:
                        SolidCount++;
                        break;
                    case Kind.Door:
                        DoorCount++;
                        doorNames.Add(entry.DoorClosable ? entry.Name : entry.Name + " (never closed: key/one-way)");
                        break;
                    default:
                        CreatureCount++;
                        creatureNames.Add(entry.Name + (entry.Boss ? " [boss]" : "") + (entry.Animal ? " [animal]" : "") + (entry.Tameable ? " [tameable]" : "") + " <" + entry.Faction + ">");
                        break;
                }
            }

            Log.Always($"prefab catalog: {WardCount} player ward type(s) [{string.Join(", ", wardNames)}], {DoorCount} door type(s), {CreatureCount} creature type(s), {SolidCount} solid type(s) kept clear of bounced creatures.");
            Log.Info($"doors: {string.Join(", ", doorNames)}");
            Log.Info($"creatures: {string.Join(", ", creatureNames)}");
        }

        private static Entry? Classify(GameObject prefab)
        {
            PrivateArea ward = prefab.GetComponent<PrivateArea>();
            if (ward != null)
            {
                if (ward.m_ownerFaction != Character.Faction.Players)
                {
                    return null;
                }
                return new Entry { Kind = Kind.Ward, Name = prefab.name, WardRadius = ward.m_radius };
            }

            Door door = prefab.GetComponent<Door>();
            if (door != null)
            {
                // Key doors (crypts, dungeon gates) and one-way doors cannot be closed by players either; leave them.
                return new Entry { Kind = Kind.Door, Name = prefab.name, DoorClosable = door.m_keyItem == null && !door.m_canNotBeClosed };
            }

            Character character = prefab.GetComponent<Character>();
            if (character == null)
            {
                // Not a creature: is it something solid a creature must not be bounced into?
                if (prefab.GetComponent<WearNTear>() != null || prefab.GetComponent<TreeBase>() != null || prefab.GetComponent<TreeLog>() != null
                    || prefab.GetComponent<MineRock>() != null || prefab.GetComponent<MineRock5>() != null)
                {
                    return new Entry { Kind = Kind.Solid, Name = prefab.name };
                }
                return null;
            }
            if (character is Player)
            {
                return null;
            }
            BaseAI ai = prefab.GetComponent<BaseAI>();
            if (ai == null)
            {
                return null;
            }
            Tameable tameable = prefab.GetComponent<Tameable>();
            return new Entry
            {
                Kind = Kind.Creature,
                Name = prefab.name,
                Faction = character.m_faction,
                Boss = character.m_boss || character.m_faction == Character.Faction.Boss,
                Animal = ai is AnimalAI,
                Tameable = tameable != null,
                TamingTime = tameable != null ? tameable.m_tamingTime : 0f,
                Flying = character.m_flying,
                Sea = ai is MonsterAI monster && monster.m_avoidLand
            };
        }
    }
}
