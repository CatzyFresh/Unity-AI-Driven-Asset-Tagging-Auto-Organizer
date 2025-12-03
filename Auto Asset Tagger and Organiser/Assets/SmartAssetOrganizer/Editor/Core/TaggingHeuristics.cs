// Assets/SmartAssetOrganizer/Editor/Core/TaggingHeuristics.cs
using System;
using System.Collections.Generic;
using System.Linq;

namespace CatzyFresh.SmartAssetOrganizer
{
    /// <summary>
    /// Provides heuristic tag suggestions based on asset metadata.
    /// This is non-AI, purely rule-based, and safe for all projects.
    /// </summary>
    public static class TaggingHeuristics
    {
        public static List<string> SuggestTags(ScannedAssetInfo asset)
        {
            if (asset == null)
                throw new ArgumentNullException(nameof(asset));

            var tags = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            AddTypeBasedTags(asset, tags);
            AddNameAndPathBasedTags(asset, tags);

            // You can enforce consistent casing here
            return tags
                .Select(t => t.Trim())
                .Where(t => !string.IsNullOrEmpty(t))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(t => t)
                .ToList();
        }

        private static void AddTypeBasedTags(ScannedAssetInfo asset, HashSet<string> tags)
        {
            switch (asset.Kind)
            {
                case AssetKind.Texture:
                    tags.Add("Texture");
                    break;
                case AssetKind.Material:
                    tags.Add("Material");
                    break;
                case AssetKind.Prefab:
                    tags.Add("Prefab");
                    break;
                case AssetKind.Audio:
                    tags.Add("Audio");
                    break;
                case AssetKind.Script:
                    tags.Add("Script");
                    break;
                case AssetKind.Scene:
                    tags.Add("Scene");
                    break;
                case AssetKind.Shader:
                    tags.Add("Shader");
                    break;
                case AssetKind.Sprite:
                    tags.Add("Sprite");
                    break;
                case AssetKind.Model:
                    tags.Add("Model");
                    break;
                case AssetKind.Animation:
                    tags.Add("Animation");
                    break;
                case AssetKind.Other:
                case AssetKind.Unknown:
                    // no default tag
                    break;
            }
        }

        private static void AddNameAndPathBasedTags(ScannedAssetInfo asset, HashSet<string> tags)
        {
            var name = asset.FileName.ToLowerInvariant();
            var path = asset.Path.ToLowerInvariant();

            void AddIfContains(string keyword, string tag)
            {
                if (name.Contains(keyword) || path.Contains(keyword))
                    tags.Add(tag);
            }

            // UI / UX related
            AddIfContains("ui", "UI");
            AddIfContains("icon", "UI-Icon");
            AddIfContains("button", "UI-Button");
            AddIfContains("hud", "UI");
            AddIfContains("cursor", "UI");

            // Backgrounds / overlays
            AddIfContains("bg_", "Background");
            AddIfContains("background", "Background");
            AddIfContains("overlay", "Overlay");

            // Environment
            AddIfContains("tree", "Environment");
            AddIfContains("rock", "Environment");
            AddIfContains("grass", "Environment");
            AddIfContains("bush", "Environment");
            AddIfContains("ground", "Environment");
            AddIfContains("terrain", "Environment");
            AddIfContains("env_", "Environment");

            // Characters & enemies
            AddIfContains("char_", "Character");
            AddIfContains("character", "Character");
            AddIfContains("npc", "Character");
            AddIfContains("player", "Character");
            AddIfContains("hero", "Character");
            AddIfContains("enemy", "Enemy");
            AddIfContains("monster", "Enemy");
            AddIfContains("boss", "Enemy");

            // Audio
            AddIfContains("sfx", "SFX");
            AddIfContains("fx_", "SFX");
            AddIfContains("impact", "SFX");
            AddIfContains("hit", "SFX");
            AddIfContains("footstep", "SFX");

            AddIfContains("bgm", "Music");
            AddIfContains("music", "Music");
            AddIfContains("ambient", "Ambience");
            AddIfContains("loop", "Loop");

            // Art styles
            AddIfContains("lowpoly", "LowPoly");
            AddIfContains("low_poly", "LowPoly");
            AddIfContains("pixel", "PixelArt");
            AddIfContains("8bit", "PixelArt");
            AddIfContains("16bit", "PixelArt");
            AddIfContains("handpainted", "HandPainted");
            AddIfContains("hand_painted", "HandPainted");

            // Tech / pipeline tags
            AddIfContains("mobile", "Mobile");
            AddIfContains("android", "Mobile");
            AddIfContains("ios", "Mobile");
            AddIfContains("hdrp", "HDRP");
            AddIfContains("urp", "URP");
            AddIfContains("lit", "Lit");
            AddIfContains("unlit", "Unlit");

            // Normal maps & masks
            AddIfContains("_n", "NormalMap");
            AddIfContains("normal", "NormalMap");
            AddIfContains("_nm", "NormalMap");
            AddIfContains("roughness", "Roughness");
            AddIfContains("metal", "Metallic");
            AddIfContains("ao", "AmbientOcclusion");
            AddIfContains("mask", "Mask");

            // Fonts
            if (name.EndsWith(".ttf") || name.EndsWith(".otf"))
            {
                tags.Add("Font");
            }

            // Animation controllers (name-based hint)
            AddIfContains("controller", "AnimController");
            AddIfContains("animator", "AnimController");

        }
    }
}
