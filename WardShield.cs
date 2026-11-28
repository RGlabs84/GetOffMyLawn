using System.Collections.Generic;
using UnityEngine;

namespace GetOffMyLawn
{
    /// <summary>
    /// Makes an active ward visibly react when this mod bounces or despawns a creature inside it, and keeps
    /// its shield dome continuously visible while active, by firing PrivateArea's own "FlashShield" networked
    /// RPC - the same shimmer vanilla plays when a player is denied building there. PrivateArea registers that
    /// RPC on every ward's ZNetView (RPC_FlashShield -&gt; m_flashEffect), so routing it by the ward's ZDOID alone
    /// reaches every already-connected client with nothing to install: a dedicated server has no PrivateArea
    /// instance to call through, but ZRoutedRpc dispatches by ZDOID over the network regardless of whether the
    /// sender has anything instantiated, and only clients that have that ward's GameObject in view (i.e. close
    /// enough to plausibly see it) resolve the ZDOID to an instance and play the effect. Server-side reuse of
    /// a vanilla RPC, not a new asset.
    /// </summary>
    internal sealed class WardShield
    {
        private readonly Dictionary<ZDOID, float> _lastPulse = new Dictionary<ZDOID, float>();
        private readonly Dictionary<ZDOID, float> _lastReactiveFlash = new Dictionary<ZDOID, float>();

        public void Reset()
        {
            _lastPulse.Clear();
            _lastReactiveFlash.Clear();
        }

        /// <summary>
        /// Periodic pulse to keep active wards visibly shielded when AlwaysVisible is enabled.
        /// </summary>
        public void UpdateActiveWards(List<WardZone> wards, float now)
        {
            if (!GomlConfig.ShieldEnabled.Value || !GomlConfig.AlwaysVisible.Value)
            {
                return;
            }
            float interval = Mathf.Max(0.5f, GomlConfig.AlwaysVisibleInterval.Value);
            for (int i = 0; i < wards.Count; i++)
            {
                ZDOID wardId = wards[i].Id;
                if (!_lastPulse.TryGetValue(wardId, out float last) || now - last >= interval)
                {
                    _lastPulse[wardId] = now;
                    ZRoutedRpc.instance?.InvokeRoutedRPC(ZNetView.Everybody, wardId, "FlashShield");
                }
            }
        }

        /// <summary>
        /// Flash <paramref name="wardId"/>'s shield, throttled per ward: vanilla's own m_flashAvailable guard
        /// only stops a client's own local calls to FlashShield(), not a routed RPC arriving from elsewhere, so
        /// without this a monster repeatedly charging the same edge would flash it dozens of times a
        /// second.
        /// </summary>
        public void Flash(ZDOID wardId, float now)
        {
            if (!GomlConfig.ShieldEnabled.Value)
            {
                return;
            }
            if (_lastReactiveFlash.TryGetValue(wardId, out float last) && now - last < GomlConfig.ShieldMinInterval.Value)
            {
                return;
            }
            _lastReactiveFlash[wardId] = now;
            _lastPulse[wardId] = now;
            ZRoutedRpc.instance?.InvokeRoutedRPC(ZNetView.Everybody, wardId, "FlashShield");
        }
    }
}
