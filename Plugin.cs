using System;
using System.IO;
using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace GetOffMyLawn
{
    /// <summary>
    /// Get Off My Lawn - server-side ward enhancements for Valheim 1.0: active player wards keep wild
    /// creatures out, and doors inside them close themselves. Runs entirely on the dedicated server (or a
    /// player-host) against the world's ZDO data; nobody connecting installs anything.
    /// </summary>
    [BepInPlugin(ModGUID, ModName, ModVersion)]
    public class GetOffMyLawnPlugin : BaseUnityPlugin
    {
        public const string ModGUID = "wubarrk.getoffmylawn";
        public const string ModName = "GetOffMyLawn";
        public const string ModVersion = "0.3.4";

        private const float ConfigPollInterval = 5f;

        public static GetOffMyLawnPlugin Instance { get; private set; } = null!;

        private readonly Harmony _harmony = new Harmony(ModGUID);
        private WardEnforcer? _enforcer;
        private float _configPollTimer;
        private DateTime _configStamp;

        private void Awake()
        {
            Instance = this;
            Log.Init(Logger);
            GomlConfig.Bind(Config);
            _configStamp = ReadConfigStamp();

            Log.Always($"Starting {ModName} v{ModVersion} (server-side only, built for Valheim 1.0+)...");
            try
            {
                _harmony.PatchAll(typeof(OwnershipHold.SetOwnerGuard));
                _harmony.PatchAll(typeof(SpawnGuard));
            }
            catch (Exception ex)
            {
                // Without the guard a bounce can still land, it just loses to vanilla's ownership sweep now and then.
                Log.Warn($"could not patch ZDO.SetOwner ({ex.GetType().Name}: {ex.Message}) - running without the ownership guard; a small share of corrections may be lost to the vanilla ownership sweep.");
            }
            _enforcer = new WardEnforcer();
            Log.Always($"{ModName} initialized.");
        }

        private void Update()
        {
            PollConfigFile();
            try
            {
                _enforcer?.Tick(Time.deltaTime);
            }
            catch (Exception ex)
            {
                Log.Error($"tick failed: {ex}");
            }
        }

        private void OnDestroy()
        {
            OwnershipHold.Clear();
            try
            {
                _harmony.UnpatchSelf();
            }
            catch
            {
            }
        }

        /// <summary>
        /// Admins edit the cfg on a running server; pick the edit up without a restart. SaveOnConfigSet is
        /// parked during the reload because every re-applied value would otherwise rewrite the file and
        /// trigger another reload on the next poll.
        /// </summary>
        private void PollConfigFile()
        {
            _configPollTimer += Time.deltaTime;
            if (_configPollTimer < ConfigPollInterval)
            {
                return;
            }
            _configPollTimer = 0f;
            try
            {
                DateTime stamp = ReadConfigStamp();
                if (stamp == _configStamp)
                {
                    return;
                }
                bool save = Config.SaveOnConfigSet;
                Config.SaveOnConfigSet = false;
                try
                {
                    Config.Reload();
                }
                finally
                {
                    Config.SaveOnConfigSet = save;
                }
                _configStamp = ReadConfigStamp();
                Log.Always("config file changed on disk - settings reloaded.");
            }
            catch (Exception ex)
            {
                Log.Warn($"config reload failed: {ex.GetType().Name}: {ex.Message}");
            }
        }

        private DateTime ReadConfigStamp()
        {
            try
            {
                return File.Exists(Config.ConfigFilePath) ? File.GetLastWriteTimeUtc(Config.ConfigFilePath) : DateTime.MinValue;
            }
            catch
            {
                return DateTime.MinValue;
            }
        }
    }
}
