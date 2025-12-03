// Assets/SmartAssetOrganizer/Editor/Core/OrganizeModels.cs
using System;

namespace CatzyFresh.SmartAssetOrganizer
{
    /// <summary>
    /// Represents a suggested move for an asset.
    /// </summary>
    public sealed class MoveSuggestion
    {
        public ScannedAssetInfo Asset { get; }
        public string FromPath { get; }
        public string ToPath { get; }
        public bool IsSelected;

        public MoveSuggestion(ScannedAssetInfo asset, string fromPath, string toPath)
        {
            Asset = asset ?? throw new ArgumentNullException(nameof(asset));
            FromPath = fromPath ?? throw new ArgumentNullException(nameof(fromPath));
            ToPath = toPath ?? throw new ArgumentNullException(nameof(toPath));
            IsSelected = true;
        }

        public override string ToString()
        {
            return $"{FromPath} → {ToPath}";
        }
    }
}
