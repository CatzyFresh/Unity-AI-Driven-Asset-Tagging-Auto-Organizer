// Assets/SmartAssetOrganizer/Editor/Data/TagDatabase.cs
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace CatzyFresh.SmartAssetOrganizer
{
    /// <summary>
    /// Central database for asset tags.
    /// Editor-only ScriptableObject stored in the project.
    /// </summary>
    public sealed class TagDatabase : ScriptableObject
    {
        [SerializeField]
        private List<AssetTagEntry> entries = new List<AssetTagEntry>();

        private readonly Dictionary<string, AssetTagEntry> _cache =
            new Dictionary<string, AssetTagEntry>();

        public IReadOnlyList<AssetTagEntry> Entries => entries;

        /// <summary>
        /// Returns the tag entry for this GUID, creating it if necessary.
        /// </summary>
        public AssetTagEntry GetOrCreateEntry(string guid)
        {
            if (string.IsNullOrEmpty(guid))
                throw new ArgumentException("GUID cannot be null or empty.", nameof(guid));

            if (_cache.TryGetValue(guid, out var existing))
                return existing;

            var entry = entries.FirstOrDefault(e => e.assetGuid == guid);
            if (entry == null)
            {
                entry = new AssetTagEntry { assetGuid = guid };
                entries.Add(entry);
            }

            _cache[guid] = entry;
            return entry;
        }

        public AssetTagEntry GetEntryOrNull(string guid)
        {
            if (string.IsNullOrEmpty(guid))
                return null;

            if (_cache.TryGetValue(guid, out var existing))
                return existing;

            var entry = entries.FirstOrDefault(e => e.assetGuid == guid);
            if (entry != null)
            {
                _cache[guid] = entry;
            }

            return entry;
        }

        public void RemoveEntry(string guid)
        {
            if (string.IsNullOrEmpty(guid))
                return;

            var idx = entries.FindIndex(e => e.assetGuid == guid);
            if (idx >= 0)
            {
                entries.RemoveAt(idx);
                _cache.Remove(guid);
            }
        }

        public void ClearCache()
        {
            _cache.Clear();
        }

        #region Static Helpers

        private const string DefaultAssetPath =
            "Assets/SmartAssetOrganizer/Data/TagDatabase.asset";

        public static TagDatabase FindOrCreateAsset()
        {
            // Try find existing first
            var guids = AssetDatabase.FindAssets("t:TagDatabase");
            if (guids != null && guids.Length > 0)
            {
                var path = AssetDatabase.GUIDToAssetPath(guids[0]);
                var db = AssetDatabase.LoadAssetAtPath<TagDatabase>(path);
                if (db != null)
                    return db;
            }

            // Create new
            var instance = CreateInstance<TagDatabase>();

            var dir = System.IO.Path.GetDirectoryName(DefaultAssetPath);
            if (!System.IO.Directory.Exists(dir))
            {
                System.IO.Directory.CreateDirectory(dir);
            }

            AssetDatabase.CreateAsset(instance, DefaultAssetPath);
            AssetDatabase.SaveAssets();

            Debug.Log($"[SmartAssetOrganizer] Created TagDatabase at {DefaultAssetPath}");
            return instance;
        }

        #endregion
    }
}
