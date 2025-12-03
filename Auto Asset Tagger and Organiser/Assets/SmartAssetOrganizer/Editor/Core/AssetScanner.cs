// Assets/SmartAssetOrganizer/Editor/Core/AssetScanner.cs
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace CatzyFresh.SmartAssetOrganizer
{
    /// <summary>
    /// Scans assets in the project and returns metadata used by the organizer.
    /// </summary>
    public static class AssetScanner
    {
        /// <summary>
        /// Scans all assets under the given root folder (e.g. "Assets/"),
        /// returns a list of ScannedAssetInfo.
        /// </summary>
        public static List<ScannedAssetInfo> Scan(string rootFolder)
        {
            if (string.IsNullOrEmpty(rootFolder))
                rootFolder = "Assets";

            // Note: we intentionally scan only main asset types we care about now.
            var searchFolders = new[] { rootFolder };
            var guids = AssetDatabase.FindAssets(string.Empty, searchFolders);

            var result = new List<ScannedAssetInfo>(guids.Length);

            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);

                // Skip folders
                if (AssetDatabase.IsValidFolder(path))
                    continue;

                var mainType = AssetDatabase.GetMainAssetTypeAtPath(path);
                var kind = Classify(mainType, path);
                var fileName = Path.GetFileName(path);
                long fileSize = GetFileSize(path);
                Vector2Int? textureSize = null;

                if (kind == AssetKind.Texture || kind == AssetKind.Sprite)
                {
                    var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                    if (tex != null)
                    {
                        textureSize = new Vector2Int(tex.width, tex.height);
                    }
                }

                var info = new ScannedAssetInfo(
                    guid: guid,
                    path: path,
                    fileName: fileName,
                    kind: kind,
                    unityType: mainType,
                    fileSizeBytes: fileSize,
                    textureSize: textureSize
                );

                result.Add(info);
            }

            return result;
        }

        private static AssetKind Classify(System.Type mainType, string path)
        {
            if (mainType == null)
                return AssetKind.Unknown;

            if (typeof(Texture2D).IsAssignableFrom(mainType))
            {
                // Later we can distinguish sprites vs textures by importer settings.
                return AssetKind.Texture;
            }

            if (typeof(Material).IsAssignableFrom(mainType))
                return AssetKind.Material;

            if (typeof(AudioClip).IsAssignableFrom(mainType))
                return AssetKind.Audio;

            if (typeof(MonoScript).IsAssignableFrom(mainType))
                return AssetKind.Script;

            if (path.EndsWith(".unity"))
                return AssetKind.Scene;

            if (typeof(Shader).IsAssignableFrom(mainType))
                return AssetKind.Shader;

            if (typeof(GameObject).IsAssignableFrom(mainType))
            {
                // Prefab or model prefab
                if (path.EndsWith(".fbx") || path.EndsWith(".obj") || path.EndsWith(".blend"))
                    return AssetKind.Model;

                return AssetKind.Prefab;
            }

            if (typeof(AnimationClip).IsAssignableFrom(mainType))
                return AssetKind.Animation;

            return AssetKind.Other;
        }

        private static long GetFileSize(string assetPath)
        {
            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), assetPath);
            if (!File.Exists(fullPath))
                return 0;

            try
            {
                var fi = new FileInfo(fullPath);
                return fi.Length;
            }
            catch
            {
                return 0;
            }
        }
    }
}
