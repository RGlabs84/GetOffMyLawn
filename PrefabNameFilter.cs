using System;
using System.Collections.Generic;

namespace GetOffMyLawn
{
    /// <summary>
    /// A comma-separated list of prefab names from the config, resolved to prefab hashes through the catalog
    /// (so any casing works and a typo is reported once instead of silently matching nothing). Re-resolved
    /// whenever the config string or the catalog generation changes.
    /// </summary>
    internal sealed class PrefabNameFilter
    {
        private readonly string _settingName;
        private readonly HashSet<int> _hashes = new HashSet<int>();
        private string? _raw;
        private int _generation = -1;

        public PrefabNameFilter(string settingName)
        {
            _settingName = settingName;
        }

        public bool Contains(int prefabHash)
        {
            return _hashes.Count != 0 && _hashes.Contains(prefabHash);
        }

        public void Refresh(string? configured, PrefabCatalog catalog)
        {
            string raw = configured ?? "";
            if (_generation == catalog.Generation && string.Equals(raw, _raw, StringComparison.Ordinal))
            {
                return;
            }
            _generation = catalog.Generation;
            _raw = raw;
            _hashes.Clear();
            foreach (string entry in raw.Split(','))
            {
                string name = entry.Trim();
                if (name.Length == 0)
                {
                    continue;
                }
                if (catalog.TryResolve(name, out int hash))
                {
                    _hashes.Add(hash);
                }
                else
                {
                    // Still honour the exact spelling: a prefab from a mod that registers after our catalog was built.
                    _hashes.Add(name.GetStableHashCode());
                    Log.Warn($"{_settingName}: no ward, door or creature prefab named '{name}' is known to this world - kept as an exact-name match only.");
                }
            }
        }
    }
}
