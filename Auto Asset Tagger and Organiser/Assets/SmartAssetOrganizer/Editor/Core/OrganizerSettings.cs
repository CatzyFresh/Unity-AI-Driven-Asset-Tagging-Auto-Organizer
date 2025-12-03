// Assets/SmartAssetOrganizer/Editor/Core/OrganizerSettings.cs
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace CatzyFresh.SmartAssetOrganizer
{
    /// <summary>
    /// ScriptableObject storing all organization rules.
    /// </summary>
    public sealed class OrganizerSettings : ScriptableObject
    {
        [SerializeField]
        private List<OrganizeRule> rules = new List<OrganizeRule>();
        public IReadOnlyList<OrganizeRule> Rules => rules;

        private const string DefaultAssetPath =
            "Assets/SmartAssetOrganizer/Data/OrganizerSettings.asset";

        /// <summary>
        /// Loads the settings asset from the known path, or finds/migrates it,
        /// or creates a new one with default rules.
        /// </summary>
        public static OrganizerSettings FindOrCreateAsset()
        {
            // 1. Try known default path
            var existing = AssetDatabase.LoadAssetAtPath<OrganizerSettings>(DefaultAssetPath);
            if (existing != null)
                return existing;

            // 2. Fallback: search by type (in case user moved it)
            var guids = AssetDatabase.FindAssets("t:OrganizerSettings");
            if (guids != null && guids.Length > 0)
            {
                var path = AssetDatabase.GUIDToAssetPath(guids[0]);
                var found = AssetDatabase.LoadAssetAtPath<OrganizerSettings>(path);
                if (found != null)
                    return found;
            }

            // 3. Create new with sensible defaults
            var instance = CreateInstance<OrganizerSettings>();
            instance.InitializeDefaultRules();

            var dir = Path.GetDirectoryName(DefaultAssetPath);
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            AssetDatabase.CreateAsset(instance, DefaultAssetPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[SmartAssetOrganizer] Created OrganizerSettings at {DefaultAssetPath}");
            return instance;
        }

        /// <summary>
        /// Resets the rules list back to the default set.
        /// </summary>
        public void ResetToDefaults()
        {
            InitializeDefaultRules();
            EditorUtility.SetDirty(this);
        }

        /// <summary>
        /// Predefined, ready-to-use rules that implement a practical folder architecture.
        /// Order matters: more specific rules first, then fallbacks.
        /// </summary>
        private void InitializeDefaultRules()
        {
            rules = new List<OrganizeRule>
            {
                // =======================
                // SCENES
                // =======================
                new OrganizeRule
                {
                    enabled = true,
                    ruleName = "Scenes / All scenes",
                    allowedKinds = new List<AssetKind> { AssetKind.Scene },
                    targetFolder = "Assets/Scenes",
                    createFolderIfMissing = true
                },

                // =======================
                // SCRIPTS
                // =======================

                // Editor scripts: file or path contains "editor"
                new OrganizeRule
                {
                    enabled = true,
                    ruleName = "Scripts / Editor",
                    allowedKinds = new List<AssetKind> { AssetKind.Script },
                    nameContains = "editor",
                    targetFolder = "Assets/Scripts/Editor",
                    createFolderIfMissing = true
                },
                new OrganizeRule
                {
                    enabled = true,
                    ruleName = "Scripts / Editor (by path)",
                    allowedKinds = new List<AssetKind> { AssetKind.Script },
                    pathContains = "/editor/",
                    targetFolder = "Assets/Scripts/Editor",
                    createFolderIfMissing = true
                },

                // All other scripts → Runtime
                new OrganizeRule
                {
                    enabled = true,
                    ruleName = "Scripts / Runtime",
                    allowedKinds = new List<AssetKind> { AssetKind.Script },
                    targetFolder = "Assets/Scripts/Runtime",
                    createFolderIfMissing = true
                },

                // =======================
                // PREFABS
                // =======================

                new OrganizeRule
                {
                    enabled = true,
                    ruleName = "Prefabs / UI",
                    allowedKinds = new List<AssetKind> { AssetKind.Prefab },
                    requiredTag = "UI",
                    targetFolder = "Assets/Prefabs/UI",
                    createFolderIfMissing = true
                },
                new OrganizeRule
                {
                    enabled = true,
                    ruleName = "Prefabs / Characters",
                    allowedKinds = new List<AssetKind> { AssetKind.Prefab },
                    requiredTag = "Character",
                    targetFolder = "Assets/Prefabs/Characters",
                    createFolderIfMissing = true
                },
                new OrganizeRule
                {
                    enabled = true,
                    ruleName = "Prefabs / Environment",
                    allowedKinds = new List<AssetKind> { AssetKind.Prefab },
                    requiredTag = "Environment",
                    targetFolder = "Assets/Prefabs/Environment",
                    createFolderIfMissing = true
                },
                // Fallback: any prefab → Common
                new OrganizeRule
                {
                    enabled = true,
                    ruleName = "Prefabs / Common",
                    allowedKinds = new List<AssetKind> { AssetKind.Prefab },
                    targetFolder = "Assets/Prefabs/Common",
                    createFolderIfMissing = true
                },

                // =======================
                // MATERIALS
                // =======================

                new OrganizeRule
                {
                    enabled = true,
                    ruleName = "Materials / Characters",
                    allowedKinds = new List<AssetKind> { AssetKind.Material },
                    requiredTag = "Character",
                    targetFolder = "Assets/Art/Materials/Characters",
                    createFolderIfMissing = true
                },
                new OrganizeRule
                {
                    enabled = true,
                    ruleName = "Materials / Environment",
                    allowedKinds = new List<AssetKind> { AssetKind.Material },
                    requiredTag = "Environment",
                    targetFolder = "Assets/Art/Materials/Environment",
                    createFolderIfMissing = true
                },
                new OrganizeRule
                {
                    enabled = true,
                    ruleName = "Materials / UI",
                    allowedKinds = new List<AssetKind> { AssetKind.Material },
                    requiredTag = "UI",
                    targetFolder = "Assets/Art/Materials/UI",
                    createFolderIfMissing = true
                },
                new OrganizeRule
                {
                    enabled = true,
                    ruleName = "Materials / Common",
                    allowedKinds = new List<AssetKind> { AssetKind.Material },
                    targetFolder = "Assets/Art/Materials/Common",
                    createFolderIfMissing = true
                },

                // =======================
                // TEXTURES & SPRITES
                // =======================

                new OrganizeRule
                {
                    enabled = true,
                    ruleName = "Textures / UI Icons",
                    allowedKinds = new List<AssetKind> { AssetKind.Texture },
                    requiredTag = "UI-Icon",
                    targetFolder = "Assets/Art/Textures/UI/Icons",
                    createFolderIfMissing = true
                },
                new OrganizeRule
                {
                    enabled = true,
                    ruleName = "Textures / UI Backgrounds",
                    allowedKinds = new List<AssetKind> { AssetKind.Texture },
                    requiredTag = "Background",
                    targetFolder = "Assets/Art/Textures/UI/Backgrounds",
                    createFolderIfMissing = true
                },
                new OrganizeRule
                {
                    enabled = true,
                    ruleName = "Textures / UI General",
                    allowedKinds = new List<AssetKind> { AssetKind.Texture },
                    requiredTag = "UI",
                    targetFolder = "Assets/Art/Textures/UI/Sprites",
                    createFolderIfMissing = true
                },
                new OrganizeRule
                {
                    enabled = true,
                    ruleName = "Textures / Characters",
                    allowedKinds = new List<AssetKind> { AssetKind.Texture },
                    requiredTag = "Character",
                    targetFolder = "Assets/Art/Textures/Characters",
                    createFolderIfMissing = true
                },
                new OrganizeRule
                {
                    enabled = true,
                    ruleName = "Textures / Environment",
                    allowedKinds = new List<AssetKind> { AssetKind.Texture },
                    requiredTag = "Environment",
                    targetFolder = "Assets/Art/Textures/Environment",
                    createFolderIfMissing = true
                },
                // Fallback: any texture → Common
                new OrganizeRule
                {
                    enabled = true,
                    ruleName = "Textures / Common",
                    allowedKinds = new List<AssetKind> { AssetKind.Texture },
                    targetFolder = "Assets/Art/Textures/Common",
                    createFolderIfMissing = true
                },

                // =======================
                // ANIMATION (CLIPS + CONTROLLERS)
                // =======================

                new OrganizeRule
                {
                    enabled = true,
                    ruleName = "Animation / Controllers (by name)",
                    allowedKinds = new List<AssetKind> { AssetKind.Animation },
                    nameContains = "controller",
                    targetFolder = "Assets/Animation/Controllers",
                    createFolderIfMissing = true
                },
                new OrganizeRule
                {
                    enabled = true,
                    ruleName = "Animation / Controllers (AnimController tag)",
                    allowedKinds = new List<AssetKind> { AssetKind.Animation },
                    requiredTag = "AnimController",
                    targetFolder = "Assets/Animation/Controllers",
                    createFolderIfMissing = true
                },
                // Other animation clips
                new OrganizeRule
                {
                    enabled = true,
                    ruleName = "Animation / Clips",
                    allowedKinds = new List<AssetKind> { AssetKind.Animation },
                    targetFolder = "Assets/Animation/Clips",
                    createFolderIfMissing = true
                },

                // =======================
                // AUDIO
                // =======================

                new OrganizeRule
                {
                    enabled = true,
                    ruleName = "Audio / UI",
                    allowedKinds = new List<AssetKind> { AssetKind.Audio },
                    pathContains = "/ui/",
                    targetFolder = "Assets/Audio/UI",
                    createFolderIfMissing = true
                },
                new OrganizeRule
                {
                    enabled = true,
                    ruleName = "Audio / SFX",
                    allowedKinds = new List<AssetKind> { AssetKind.Audio },
                    requiredTag = "SFX",
                    targetFolder = "Assets/Audio/SFX",
                    createFolderIfMissing = true
                },
                new OrganizeRule
                {
                    enabled = true,
                    ruleName = "Audio / Music",
                    allowedKinds = new List<AssetKind> { AssetKind.Audio },
                    requiredTag = "Music",
                    targetFolder = "Assets/Audio/Music",
                    createFolderIfMissing = true
                },
                new OrganizeRule
                {
                    enabled = true,
                    ruleName = "Audio / Ambience",
                    allowedKinds = new List<AssetKind> { AssetKind.Audio },
                    requiredTag = "Ambience",
                    targetFolder = "Assets/Audio/Ambience",
                    createFolderIfMissing = true
                },
                // Fallback: any audio → SFX (most common), user can tweak
                new OrganizeRule
                {
                    enabled = false, // opt-in
                    ruleName = "Audio / Other (fallback to SFX)",
                    allowedKinds = new List<AssetKind> { AssetKind.Audio },
                    targetFolder = "Assets/Audio/SFX",
                    createFolderIfMissing = true
                },

                // =======================
                // FONTS
                // =======================

                new OrganizeRule
                {
                    enabled = true,
                    ruleName = "Fonts / All fonts (Font tag)",
                    // allowedKinds left empty on purpose – we rely on Font tag,
                    // since fonts are AssetKind.Other by default.
                    requiredTag = "Font",
                    targetFolder = "Assets/Fonts",
                    createFolderIfMissing = true
                },

                // =======================
                // SHADERS
                // =======================

                new OrganizeRule
                {
                    enabled = true,
                    ruleName = "Shaders / All shaders",
                    allowedKinds = new List<AssetKind> { AssetKind.Shader },
                    targetFolder = "Assets/Shaders",
                    createFolderIfMissing = true
                },

                // =======================
                // SPECIAL FOLDERS (opt-in, disabled by default)
                // We don't want to be too aggressive with these,
                // but they are here for users who want auto-sorting.
                // =======================

                new OrganizeRule
                {
                    enabled = false,
                    ruleName = "Resources (opt-in)",
                    pathContains = "/resources/",
                    targetFolder = "Assets/Resources",
                    createFolderIfMissing = true
                },
                new OrganizeRule
                {
                    enabled = false,
                    ruleName = "StreamingAssets (opt-in)",
                    pathContains = "/streamingassets/",
                    targetFolder = "Assets/StreamingAssets",
                    createFolderIfMissing = true
                },
                new OrganizeRule
                {
                    enabled = false,
                    ruleName = "Plugins (opt-in)",
                    pathContains = "/plugins/",
                    targetFolder = "Assets/Plugins",
                    createFolderIfMissing = true
                },
                new OrganizeRule
                {
                    enabled = false,
                    ruleName = "Third-party packages (opt-in)",
                    pathContains = "/thirdparty/",
                    targetFolder = "Assets/ThirdParty",
                    createFolderIfMissing = true
                }
            };
        }
    }
}
