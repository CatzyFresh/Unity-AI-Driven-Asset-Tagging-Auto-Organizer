// Assets/SmartAssetOrganizer/Editor/Core/OrganizeRule.cs
using System;
using System.Collections.Generic;
using UnityEngine;

namespace CatzyFresh.SmartAssetOrganizer
{
    /// <summary>
    /// A single organization rule:
    /// If an asset matches the conditions, it should be placed in TargetFolder.
    /// </summary>
    [Serializable]
    public sealed class OrganizeRule
    {
        public bool enabled = true;
        public string ruleName = "New Rule";

        [Tooltip("If empty, applies to all kinds.")]
        public List<AssetKind> allowedKinds = new List<AssetKind>();

        [Tooltip("Optional: asset file name must contain this (case-insensitive).")]
        public string nameContains;

        [Tooltip("Optional: asset path must contain this (case-insensitive).")]
        public string pathContains;

        [Tooltip("Optional: asset must have this tag (case-insensitive).")]
        public string requiredTag;

        [Tooltip("Target folder (must begin with 'Assets'). Example: 'Assets/Art/Environment/Textures'")]
        public string targetFolder = "Assets";

        [Tooltip("If true, the folders will be created if they do not exist when applying moves.")]
        public bool createFolderIfMissing = true;
    }
}
