// Assets/SmartAssetOrganizer/Editor/Core/RuleEngine.cs
using System;
using System.Collections.Generic;
using System.Linq;

namespace CatzyFresh.SmartAssetOrganizer
{
    /// <summary>
    /// Evaluates OrganizerSettings rules for a given asset and tags.
    /// </summary>
    public static class RuleEngine
    {
        /// <summary>
        /// Returns the target folder for this asset according to the rules, or null if no rule applies.
        /// </summary>
        public static string GetTargetFolder(
            OrganizerSettings settings,
            ScannedAssetInfo asset,
            TagDatabase tagDatabase)
        {
            if (settings == null)
                throw new ArgumentNullException(nameof(settings));
            if (asset == null)
                throw new ArgumentNullException(nameof(asset));

            var rules = settings.Rules;
            if (rules == null || rules.Count == 0)
                return null;

            // Get tags once for this asset
            var tags = GetTagsForAsset(asset, tagDatabase);

            foreach (var rule in rules)
            {
                if (rule == null || !rule.enabled)
                    continue;

                if (!MatchesRule(rule, asset, tags))
                    continue;

                var target = rule.targetFolder;
                if (string.IsNullOrWhiteSpace(target))
                    continue;

                // Ensure basic validity: must start with "Assets"
                if (!target.Trim().StartsWith("Assets", StringComparison.Ordinal))
                    continue;

                return target.Trim();
            }

            return null;
        }

        private static bool MatchesRule(
            OrganizeRule rule,
            ScannedAssetInfo asset,
            IReadOnlyCollection<string> tags)
        {
            // Kind filter
            if (rule.allowedKinds != null && rule.allowedKinds.Count > 0)
            {
                if (!rule.allowedKinds.Contains(asset.Kind))
                    return false;
            }

            // Name filter
            if (!string.IsNullOrWhiteSpace(rule.nameContains))
            {
                var needle = rule.nameContains.Trim().ToLowerInvariant();
                if (!asset.FileName.ToLowerInvariant().Contains(needle))
                    return false;
            }

            // Path filter
            if (!string.IsNullOrWhiteSpace(rule.pathContains))
            {
                var needle = rule.pathContains.Trim().ToLowerInvariant();
                if (!asset.Path.ToLowerInvariant().Contains(needle))
                    return false;
            }

            // Tag filter
            if (!string.IsNullOrWhiteSpace(rule.requiredTag))
            {
                var needle = rule.requiredTag.Trim().ToLowerInvariant();

                if (tags == null || tags.Count == 0)
                    return false;

                bool tagMatch = tags.Any(t =>
                    !string.IsNullOrWhiteSpace(t) &&
                    t.Trim().ToLowerInvariant() == needle);

                if (!tagMatch)
                    return false;
            }

            return true;
        }

        private static IReadOnlyCollection<string> GetTagsForAsset(
            ScannedAssetInfo asset,
            TagDatabase tagDatabase)
        {
            if (tagDatabase == null)
                return Array.Empty<string>();

            var entry = tagDatabase.GetEntryOrNull(asset.Guid);
            if (entry == null || entry.tags == null)
                return Array.Empty<string>();

            return entry.tags;
        }
    }
}
