using BepInEx.Configuration;

namespace GetOffMyLawn
{
    public enum BlockMode
    {
        /// <summary>Teleport the creature back to just outside the ward's edge (the default - looks like the ward repels it).</summary>
        Bounce,
        /// <summary>Remove the creature outright the moment it is found inside a ward.</summary>
        Despawn
    }

    internal static class GomlConfig
    {
        // 1 - General
        public static ConfigEntry<bool> Enabled = null!;
        public static ConfigEntry<bool> VerboseLogging = null!;
        public static ConfigEntry<float> ScanInterval = null!;
        public static ConfigEntry<float> HandBackDelay = null!;

        // 2 - Creature Blocking
        public static ConfigEntry<bool> CreatureBlockingEnabled = null!;
        public static ConfigEntry<BlockMode> Mode = null!;
        public static ConfigEntry<float> WardRadius = null!;
        public static ConfigEntry<float> RadiusBonus = null!;
        public static ConfigEntry<float> BounceMargin = null!;
        public static ConfigEntry<float> MaxVerticalDistance = null!;
        public static ConfigEntry<bool> IncludeAnimals = null!;
        public static ConfigEntry<bool> IncludeBosses = null!;
        public static ConfigEntry<bool> IncludeEventCreatures = null!;
        public static ConfigEntry<bool> SkipTamingInProgress = null!;
        public static ConfigEntry<string> ExcludedFactions = null!;
        public static ConfigEntry<string> ExcludedPrefabs = null!;
        public static ConfigEntry<int> DespawnAfterBounces = null!;
        public static ConfigEntry<float> BounceWindowSeconds = null!;
        public static ConfigEntry<bool> NoSpawnInsideWards = null!;

        // 3 - Auto Close Doors
        public static ConfigEntry<bool> AutoCloseEnabled = null!;
        public static ConfigEntry<float> AutoCloseDelay = null!;
        public static ConfigEntry<float> PlayerClearance = null!;
        public static ConfigEntry<bool> AutoCloseOnlyInsideWards = null!;
        public static ConfigEntry<string> ExcludedDoorPrefabs = null!;

        // 4 - Visible Shield
        public static ConfigEntry<bool> ShieldEnabled = null!;
        public static ConfigEntry<bool> AlwaysVisible = null!;
        public static ConfigEntry<float> AlwaysVisibleInterval = null!;
        public static ConfigEntry<float> ShieldMinInterval = null!;
        // 5 - Trespass Notice
        public static ConfigEntry<bool> TrespassEnabled = null!;
        public static ConfigEntry<float> TrespassCooldownSeconds = null!;
        public static ConfigEntry<bool> TrespassFlashShield = null!;

        public static void Bind(ConfigFile config)
        {
            const string general = "1 - General";
            Enabled = config.Bind(general, "Enabled", true,
                "Master switch. Off = the mod scans nothing and touches nothing (ownership holds already in flight are still handed back).");
            VerboseLogging = config.Bind(general, "VerboseLogging", false,
                "Log every bounce, despawn and door close individually. Off = a summary line every 5 minutes when anything happened.");
            ScanInterval = config.Bind(general, "ScanInterval", 0.3f,
                new ConfigDescription("Seconds between scans of the ZDOs around every connected player. Lower = creatures get less far into a ward before being pushed out, at the cost of more server CPU. 0.3 keeps a running troll to roughly one stride inside the edge.",
                    new AcceptableValueRange<float>(0.1f, 5f)));
            HandBackDelay = config.Bind(general, "OwnershipHandBackDelay", 0.75f,
                new ConfigDescription("Seconds the server keeps ownership of a creature or door it just corrected before handing it back to the nearest client. The owning client must observe at least one frame where it is NOT the owner for its ZSyncTransform to snap the object to the server-written position; below ~0.3 that can be lost on a laggy link, above ~2 the creature sits frozen for that long.",
                    new AcceptableValueRange<float>(0.2f, 3f)));

            const string creatures = "2 - Creature Blocking";
            CreatureBlockingEnabled = config.Bind(creatures, "Enabled", true,
                "Keep wild creatures out of every ACTIVE player ward. Only wards a player has switched on count, exactly like vanilla's build protection.");
            Mode = config.Bind(creatures, "Mode", BlockMode.Bounce,
                "Bounce = teleport the creature to just outside the ward edge every time it is found inside (the ward visibly repels it). Despawn = delete it outright.");
            WardRadius = config.Bind(creatures, "WardRadius", 32f,
                new ConfigDescription("Effective barrier radius in metres of an active ward for creature blocking and door auto-closing. Default is 32m, exactly matching vanilla Valheim's guard_stone radius. Set to 0 to use each ward prefab's native radius. Note: On vanilla clients without client-side mods, player building protection (CheckAccess) is evaluated locally on the client using the client's fixed 32m prefab value; this server setting governs all creature repelling/bouncing/despawning boundaries and door closing zones.",
                    new AcceptableValueRange<float>(0f, 150f)));
            RadiusBonus = config.Bind(creatures, "RadiusBonus", 0f,
                new ConfigDescription("Extra metres added to the ward radius (on top of WardRadius) for creature blocking only. Building protection is untouched.",
                    new AcceptableValueRange<float>(0f, 50f)));
            BounceMargin = config.Bind(creatures, "BounceMargin", 2f,
                new ConfigDescription("How far outside the (radius + RadiusBonus) edge a bounced creature is placed. Too small and it re-enters on its next stride.",
                    new AcceptableValueRange<float>(0.5f, 20f)));
            MaxVerticalDistance = config.Bind(creatures, "MaxVerticalDistance", 30f,
                new ConfigDescription("A creature more than this many metres above or below the ward stone is ignored, so a hilltop ward does not police a cave underneath it. 0 = ignore height completely (vanilla's own ward test is purely horizontal).",
                    new AcceptableValueRange<float>(0f, 500f)));
            IncludeAnimals = config.Bind(creatures, "IncludeAnimals", true,
                "Also block passive/fleeing animals (AnimalAI: deer, hares, etc.). Off = only MonsterAI creatures are blocked.");
            IncludeBosses = config.Bind(creatures, "IncludeBosses", false,
                "Also block bosses. Off by default: bouncing a boss out of a ward makes boss fights trivial and looks bad.");
            IncludeEventCreatures = config.Bind(creatures, "IncludeEventCreatures", true,
                "Also block raid/event creatures. On = an active ward keeps a raid out of the base entirely. Off = raids behave as vanilla.");
            SkipTamingInProgress = config.Bind(creatures, "SkipTamingInProgress", true,
                "Never bounce a wild tameable creature whose taming has already started (its TameTimeLeft is below the prefab's taming time), so a boar or wolf being tamed inside a warded pen stays put. Tamed creatures are always left alone regardless.");
            ExcludedFactions = config.Bind(creatures, "ExcludedFactions", "Players,PlayerSpawned,TrainingDummy",
                "Comma-separated Character.Faction names that are never blocked. Valid: Players, AnimalsVeg, ForestMonsters, Undead, Demon, MountainMonsters, SeaMonsters, PlainsMonsters, Boss, MistlandsMonsters, Dverger, PlayerSpawned, TrainingDummy, DeepNorth.");
            ExcludedPrefabs = config.Bind(creatures, "ExcludedPrefabs", "",
                "Comma-separated creature prefab names that are never blocked (e.g. Boar,Wolf,Deer). Case-insensitive.");
            DespawnAfterBounces = config.Bind(creatures, "DespawnAfterBounces", 0,
                new ConfigDescription("In Bounce mode: despawn a creature that has been bounced this many times within BounceWindowSeconds (a monster that keeps charging the same ward). 0 = never despawn, bounce forever.",
                    new AcceptableValueRange<int>(0, 1000)));
            BounceWindowSeconds = config.Bind(creatures, "BounceWindowSeconds", 60f,
                new ConfigDescription("The window DespawnAfterBounces counts over.", new AcceptableValueRange<float>(5f, 3600f)));

            NoSpawnInsideWards = config.Bind(creatures, "NoSpawnInsideWards", true,
                "A wild creature that SPAWNS inside an active ward is removed the moment it appears, instead of being bounced out. The same filters as a bounce apply: tamed creatures (newborns and hatched chicks are tamed from birth), bosses, summons and excluded prefabs are never touched; raid creatures follow IncludeEventCreatures.");

            const string doors = "3 - Auto Close Doors";
            AutoCloseEnabled = config.Bind(doors, "Enabled", true,
                "Automatically close doors and gates that have been left open.");
            AutoCloseDelay = config.Bind(doors, "Delay", 10f,
                new ConfigDescription("Seconds a door may stay open before it is closed.", new AcceptableValueRange<float>(1f, 600f)));
            PlayerClearance = config.Bind(doors, "PlayerClearance", 3f,
                new ConfigDescription("Do not close a door while any player is within this many metres of it (nobody gets a door shut in their face). The delay keeps counting; the door closes as soon as they step away.",
                    new AcceptableValueRange<float>(0f, 30f)));
            AutoCloseOnlyInsideWards = config.Bind(doors, "OnlyInsideWards", true,
                "On = only doors standing inside an ACTIVE player ward auto-close (the ward feature). Off = every door near a player, warded or not.");
            ExcludedDoorPrefabs = config.Bind(doors, "ExcludedDoorPrefabs", "piece_drawbridge,piece_drawbridge_log,Morkhalla_Drawbridge,wood_window",
                "Comma-separated door prefab names that are never auto-closed. Drawbridges are excluded by default because raising one under a player halfway across is worse than leaving it down, and window shutters because nobody wants their light shut off. Case-insensitive. Key doors and one-way dungeon doors are always skipped.");

            const string shield = "4 - Visible Shield";
            ShieldEnabled = config.Bind(shield, "Enabled", true,
                "Master switch for visible shield effects. When enabled, active player wards visibly display their vanilla shield dome.");
            AlwaysVisible = config.Bind(shield, "AlwaysVisible", false,
                "Keep the ward's shield shimmer continuously visible on active wards by pulsing it periodically (fully server-side, vanilla clients see the ward dome without installing anything).");
            AlwaysVisibleInterval = config.Bind(shield, "AlwaysVisibleInterval", 1.3f,
                new ConfigDescription("Seconds between shield pulses on active wards when AlwaysVisible is enabled. 1.2-1.4s creates an overlapping continuous shimmer wave; higher values produce spaced flashes.",
                    new AcceptableValueRange<float>(0.5f, 10f)));
            ShieldMinInterval = config.Bind(shield, "MinInterval", 1.5f,
                new ConfigDescription("Minimum seconds between shield flashes on the same ward when repelling creatures, so a monster repeatedly charging the same edge does not spam the effect.",
                    new AcceptableValueRange<float>(0.2f, 10f)));

            const string trespass = "5 - Trespass Notice";
            TrespassEnabled = config.Bind(trespass, "Enabled", true,
                "When a player who is neither the ward's builder nor on its permitted list walks into an active ward, whisper it to the ward's owner in game chat (only if the owner is online). Nothing to install: it is vanilla's own whisper.");
            TrespassCooldownSeconds = config.Bind(trespass, "CooldownSeconds", 300f,
                new ConfigDescription("Seconds before the same player walking into the same ward is reported again. A player is reported once per visit in any case.",
                    new AcceptableValueRange<float>(10f, 86400f)));
            TrespassFlashShield = config.Bind(trespass, "FlashShield", true,
                "Also flash the ward's shield when someone walks in uninvited, so anyone near it sees it.");
        }
    }
}
