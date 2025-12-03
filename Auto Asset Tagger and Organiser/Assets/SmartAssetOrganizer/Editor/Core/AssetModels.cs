// Assets/SmartAssetOrganizer/Editor/Core/AssetModels.cs
using System;
using System.Collections.Generic;
using UnityEngine;

namespace CatzyFresh.SmartAssetOrganizer
{
    /// <summary>
    /// High-level classification of Unity assets for this tool.
    /// </summary>
    public enum AssetKind
    {
        Unknown = 0,
        Texture,
        Material,
        Prefab,
        Audio,
        Script,
        Scene,
        Shader,
        Sprite,
        Model,
        Animation,
        Other
    }

    /// <summary>
    /// Data captured from AssetDatabase during scanning.
    /// This is in-memory only (not serialized).
    /// </summary>
    public sealed class ScannedAssetInfo
    {
        public string Guid { get; }
        public string Path { get; }
        public string FileName { get; }
        public AssetKind Kind { get; }
        public Type UnityType { get; }
        public long FileSizeBytes { get; }
        public Vector2Int? TextureSize { get; }

        public ScannedAssetInfo(
            string guid,
            string path,
            string fileName,
            AssetKind kind,
            Type unityType,
            long fileSizeBytes,
            Vector2Int? textureSize)
        {
            Guid = guid;
            Path = path;
            FileName = fileName;
            Kind = kind;
            UnityType = unityType;
            FileSizeBytes = fileSizeBytes;
            TextureSize = textureSize;
        }
    }

    /// <summary>
    /// Representation of tags applied to an asset.
    /// </summary>
    [Serializable]
    public sealed class AssetTagEntry
    {
        public string assetGuid;
        public List<string> tags = new List<string>();

        /// <summary>
        /// Optional flag: user marked this asset as "ignore" for suggestions.
        /// </summary>
        public bool isIgnored;
    }
}
