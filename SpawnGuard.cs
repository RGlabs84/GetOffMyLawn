using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace GetOffMyLawn
{
    /// <summary>
    /// 0.3.4: no spawning inside an active ward. Every creature a client spawns (SpawnSystem, creature spawners, raids)
    /// reaches the server as a NEW ZDO in a ZDOMan.RPC_ZDOData batch: CreateNewZDO(ZDOID, Vector3, int) makes it, then
    /// ZDO.Deserialize fills its prefab and data (1.0.31 decompile, ZDOMan.cs RPC_ZDOData). New ZDOs are collected while
    /// the batch runs and judged when it ends; a wild creature standing inside an active ward is despawned on the spot
    /// (vanilla's own dead-ZDO idiom; ZDOMan.m_deadZDOs stops the client re-sending it). Existing creatures that walk in
    /// are still bounced. Server-side only: a client receiving ZDO data never runs this.
    /// </summary>
    [HarmonyPatch]
    internal static class SpawnGuard
    {
        private static bool _inBatch;
        private static readonly List<ZDO> _new = new List<ZDO>();

        private static bool Active()
        {
            return ZNet.instance != null && ZNet.instance.IsServer() && GomlConfig.Enabled.Value
                && GomlConfig.CreatureBlockingEnabled.Value && GomlConfig.NoSpawnInsideWards.Value
                && WardEnforcer.Current != null && WardEnforcer.Current.Wards.Count > 0;
        }

        [HarmonyPatch(typeof(ZDOMan), "RPC_ZDOData"), HarmonyPrefix]
        private static void Begin()
        {
            _new.Clear();
            _inBatch = Active();
        }

        [HarmonyPatch(typeof(ZDOMan), "CreateNewZDO", new[] { typeof(ZDOID), typeof(Vector3), typeof(int) }), HarmonyPostfix]
        private static void Created(ZDO __result)
        {
            if (_inBatch && __result != null)
            {
                _new.Add(__result);
            }
        }

        [HarmonyPatch(typeof(ZDOMan), "RPC_ZDOData"), HarmonyFinalizer]
        private static Exception? End(Exception? __exception)
        {
            if (!_inBatch)
            {
                return __exception;
            }
            _inBatch = false;
            try
            {
                WardEnforcer? enforcer = WardEnforcer.Current;
                if (enforcer != null)
                {
                    float now = Time.time;
                    foreach (ZDO zdo in _new)
                    {
                        if (zdo != null && zdo.IsValid())
                        {
                            enforcer.Creatures.TryPreventSpawn(zdo, enforcer.Wards, enforcer.Catalog, now, enforcer.Shield);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Warn($"spawn guard: {ex.GetType().Name}: {ex.Message}");
            }
            finally
            {
                _new.Clear();
            }
            return __exception;
        }
    }
}
