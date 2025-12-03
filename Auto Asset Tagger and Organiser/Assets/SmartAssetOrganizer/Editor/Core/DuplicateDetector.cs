// Assets/SmartAssetOrganizer/Editor/Core/DuplicateDetector.cs
using System;
using System.Collections.Generic;

namespace CatzyFresh.SmartAssetOrganizer
{
    /// <summary>
    /// Finds potential duplicate assets using simple heuristics (file name + size).
    /// </summary>
    public static class DuplicateDetector
    {
        /// <summary>
        /// Returns a set of GUIDs that belong to duplicate groups.
        /// Duplicate group definition: same file name (case-insensitive) AND same file size.
        /// </summary>
        public static HashSet<string> FindDuplicateGuids(IReadOnlyList<ScannedAssetInfo> assets)
        {
            var result = new HashSet<string>(StringComparer.Ordinal);

            if (assets == null || assets.Count == 0)
                return result;

            // key: (lowercase name, size)
            var groups = new Dictionary<(string name, long size), List<ScannedAssetInfo>>();

            foreach (var asset in assets)
            {
                if (asset == null)
                    continue;

                var key = (asset.FileName.ToLowerInvariant(), asset.FileSizeBytes);
                if (!groups.TryGetValue(key, out var list))
                {
                    list = new List<ScannedAssetInfo>();
                    groups[key] = list;
                }

                list.Add(asset);
            }

            // Any group with count > 1 is considered duplicates
            foreach (var kv in groups)
            {
                var list = kv.Value;
                if (list.Count <= 1)
                    continue;

                foreach (var asset in list)
                {
                    if (!string.IsNullOrEmpty(asset.Guid))
                        result.Add(asset.Guid);
                }
            }

            return result;
        }
    }
}
