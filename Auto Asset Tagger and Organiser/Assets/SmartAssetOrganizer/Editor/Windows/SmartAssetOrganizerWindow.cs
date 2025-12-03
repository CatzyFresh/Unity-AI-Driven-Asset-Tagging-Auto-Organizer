// Assets/SmartAssetOrganizer/Editor/Windows/SmartAssetOrganizerWindow.cs
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace CatzyFresh.SmartAssetOrganizer
{
    /// <summary>
    /// Main window for Smart Asset Organizer.
    /// MVP: scanning, tag management, organization suggestions, duplicate detection & filters.
    /// </summary>
    public sealed class SmartAssetOrganizerWindow : EditorWindow
    {
        private const string WindowTitle = "Smart Asset Organizer";

        private TagDatabase _tagDatabase;
        private OrganizerSettings _organizerSettings;

        private List<ScannedAssetInfo> _scannedAssets = new List<ScannedAssetInfo>();

        private readonly List<MoveSuggestion> _moveSuggestions = new List<MoveSuggestion>();
        private readonly Dictionary<string, MoveSuggestion> _suggestionByGuid =
            new Dictionary<string, MoveSuggestion>();

        private HashSet<string> _duplicateGuids = new HashSet<string>();

        private Vector2 _scroll;
        private string _rootFolder = "Assets";
        private string _searchTerm = string.Empty;

        // Filters
        private bool _filterOnlyWithSuggestions;
        private bool _filterOnlyUntagged;
        private bool _filterOnlyDuplicates;

        [MenuItem("Tools/CatzyFresh/Smart Asset Organizer")]
        public static void ShowWindow()
        {
            var window = GetWindow<SmartAssetOrganizerWindow>();
            window.titleContent = new GUIContent(WindowTitle);
            window.Show();
        }

        private void OnEnable()
        {
            _tagDatabase = TagDatabase.FindOrCreateAsset();
            _organizerSettings = OrganizerSettings.FindOrCreateAsset();
        }

        private void OnGUI()
        {
            DrawToolbar();

            EditorGUILayout.Space();

            DrawFilterBar();

            EditorGUILayout.Space();

            DrawSummaryBar();

            EditorGUILayout.Space();

            DrawAssetList();
        }

        #region Toolbar & Filters & Summary

        private void DrawToolbar()
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                GUILayout.Label("Root Folder:", GUILayout.Width(80f));
                _rootFolder = EditorGUILayout.TextField(_rootFolder, GUILayout.MinWidth(150f));

                if (GUILayout.Button("Scan", EditorStyles.toolbarButton, GUILayout.Width(80f)))
                {
                    ScanAssets();
                }

                if (GUILayout.Button("Analyze Organization", EditorStyles.toolbarButton, GUILayout.Width(150f)))
                {
                    AnalyzeOrganization();
                }

                if (GUILayout.Button("Settings", EditorStyles.toolbarButton, GUILayout.Width(80f)))
                {
                    OrganizerSettingsWindow.ShowWindowFromMain();
                }

                GUILayout.FlexibleSpace();


                GUILayout.Label("Search:", GUILayout.Width(50f));
                _searchTerm = GUILayout.TextField(_searchTerm, EditorStyles.toolbarTextField, GUILayout.MinWidth(150f));
            }
        }

        private void DrawFilterBar()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                _filterOnlyWithSuggestions = GUILayout.Toggle(
                    _filterOnlyWithSuggestions,
                    new GUIContent("Only with suggestions", "Show only assets that have a Move To suggestion."),
                    GUILayout.Width(170f));

                _filterOnlyUntagged = GUILayout.Toggle(
                    _filterOnlyUntagged,
                    new GUIContent("Only untagged", "Show only assets that currently have no tags."),
                    GUILayout.Width(120f));

                _filterOnlyDuplicates = GUILayout.Toggle(
                    _filterOnlyDuplicates,
                    new GUIContent("Only duplicates", "Show only assets that belong to a duplicate group."),
                    GUILayout.Width(130f));
            }
        }

        private void DrawSummaryBar()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Label($"Scanned: {_scannedAssets.Count} assets", EditorStyles.boldLabel);

                int suggestionCount = _moveSuggestions.Count;
                GUILayout.Space(20f);
                GUILayout.Label($"Move suggestions: {suggestionCount}", EditorStyles.label);

                int duplicateCount = _duplicateGuids?.Count ?? 0;
                if (duplicateCount > 0)
                {
                    GUILayout.Space(20f);
                    GUILayout.Label($"Potential duplicates: {duplicateCount}", EditorStyles.label);
                }

                GUILayout.FlexibleSpace();

                using (new EditorGUI.DisabledScope(suggestionCount == 0))
                {
                    if (GUILayout.Button("Apply Selected Moves", GUILayout.Width(180f)))
                    {
                        ApplySelectedMoves();
                    }
                }
            }
        }

        #endregion

        #region Asset List

        private void DrawAssetList()
        {
            if (_scannedAssets == null || _scannedAssets.Count == 0)
            {
                EditorGUILayout.HelpBox("No assets scanned yet. Click 'Scan' to analyze your project.", MessageType.Info);
                return;
            }

            _scroll = EditorGUILayout.BeginScrollView(_scroll);

            DrawListHeader();

            foreach (var info in _scannedAssets)
            {
                if (!PassesAllFilters(info))
                    continue;

                DrawAssetRow(info);
            }

            EditorGUILayout.EndScrollView();
        }

        private void DrawListHeader()
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                GUILayout.Label("Type", GUILayout.Width(70f));
                GUILayout.Label("Name", GUILayout.Width(170f));
                GUILayout.Label("Path", GUILayout.ExpandWidth(true));
                GUILayout.Label("Move To", GUILayout.Width(230f));
                GUILayout.Label("Tags", GUILayout.Width(200f));
                GUILayout.Label("Dup", GUILayout.Width(40f));
                GUILayout.Label("Size", GUILayout.Width(80f));
            }
        }

        private void DrawAssetRow(ScannedAssetInfo info)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                // Type
                GUILayout.Label(info.Kind.ToString(), GUILayout.Width(70f));

                // Name (clickable to ping)
                if (GUILayout.Button(info.FileName, EditorStyles.label, GUILayout.Width(170f)))
                {
                    PingAsset(info.Guid);
                }

                // Path
                GUILayout.Label(info.Path, GUILayout.ExpandWidth(true));

                // Move suggestion
                DrawMoveSuggestionField(info, GUILayout.Width(230f));

                // Tags (editable)
                DrawTagsField(info, GUILayout.Width(200f));

                // Duplicate marker
                DrawDuplicateMarker(info, GUILayout.Width(40f));

                // Size
                string sizeText = info.FileSizeBytes > 0
                    ? EditorUtility.FormatBytes(info.FileSizeBytes)
                    : "-";

                GUILayout.Label(sizeText, GUILayout.Width(80f));
            }
        }

        private void DrawTagsField(ScannedAssetInfo info, params GUILayoutOption[] options)
        {
            if (_tagDatabase == null)
            {
                GUILayout.Label("-", options);
                return;
            }

            var entry = _tagDatabase.GetEntryOrNull(info.Guid);
            string currentText = entry != null && entry.tags != null && entry.tags.Count > 0
                ? string.Join(", ", entry.tags)
                : string.Empty;

            EditorGUI.BeginChangeCheck();
            var newText = EditorGUILayout.DelayedTextField(currentText, options);
            if (EditorGUI.EndChangeCheck())
            {
                ApplyTagsFromText(info.Guid, newText);
                // Refreshing suggestions is optional and triggered via Analyze.
            }
        }


        private void DrawMoveSuggestionField(ScannedAssetInfo info, params GUILayoutOption[] options)
        {
            if (_suggestionByGuid.TryGetValue(info.Guid, out var suggestion))
            {
                using (new EditorGUILayout.HorizontalScope(options))
                {
                    suggestion.IsSelected = GUILayout.Toggle(suggestion.IsSelected, GUIContent.none, GUILayout.Width(18f));

                    string targetFolder = Path.GetDirectoryName(suggestion.ToPath)?.Replace("\\", "/") ?? suggestion.ToPath;
                    GUILayout.Label(ShortenPathForDisplay(targetFolder), GUILayout.ExpandWidth(true));
                }
            }
            else
            {
                GUILayout.Label("-", options);
            }
        }

        private static string ShortenPathForDisplay(string path, int maxChars = 40)
        {
            if (string.IsNullOrEmpty(path))
                return "-";

            if (path.Length <= maxChars)
                return path;

            int keep = (maxChars - 3) / 2;
            return path.Substring(0, keep) + "..." + path.Substring(path.Length - keep);
        }


        private void DrawDuplicateMarker(ScannedAssetInfo info, params GUILayoutOption[] options)
        {
            bool isDup = _duplicateGuids != null && _duplicateGuids.Contains(info.Guid);
            if (!isDup)
            {
                GUILayout.Label(string.Empty, options);
                return;
            }

            var style = new GUIStyle(EditorStyles.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold
            };

            GUILayout.Label("⚠", style, options);
        }

        #endregion

        #region Filters

        private bool PassesAllFilters(ScannedAssetInfo info)
        {
            // Text search first
            if (!PassesSearchFilter(info))
                return false;

            // Only with suggestions?
            if (_filterOnlyWithSuggestions &&
                !_suggestionByGuid.ContainsKey(info.Guid))
            {
                return false;
            }

            // Only untagged?
            if (_filterOnlyUntagged && HasAnyTag(info.Guid))
            {
                return false;
            }

            // Only duplicates?
            if (_filterOnlyDuplicates &&
                (_duplicateGuids == null || !_duplicateGuids.Contains(info.Guid)))
            {
                return false;
            }

            return true;
        }

        private bool PassesSearchFilter(ScannedAssetInfo info)
        {
            if (string.IsNullOrEmpty(_searchTerm))
                return true;

            var term = _searchTerm.ToLowerInvariant();
            if (info.FileName.ToLowerInvariant().Contains(term) ||
                info.Path.ToLowerInvariant().Contains(term))
            {
                return true;
            }

            // Check tags as well
            if (_tagDatabase != null)
            {
                var entry = _tagDatabase.GetEntryOrNull(info.Guid);
                if (entry != null && entry.tags != null)
                {
                    foreach (var tag in entry.tags)
                    {
                        if (!string.IsNullOrEmpty(tag) &&
                            tag.ToLowerInvariant().Contains(term))
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        private bool HasAnyTag(string guid)
        {
            if (_tagDatabase == null || string.IsNullOrEmpty(guid))
                return false;

            var entry = _tagDatabase.GetEntryOrNull(guid);
            return entry != null && entry.tags != null && entry.tags.Count > 0;
        }

        #endregion

        #region Scanning & Tagging

        private void ScanAssets()
        {
            try
            {
                _scannedAssets = AssetScanner.Scan(_rootFolder);
                _moveSuggestions.Clear();
                _suggestionByGuid.Clear();

                EnsureHeuristicTagsForScannedAssets();
                RecalculateDuplicates();

                Repaint();
                Debug.Log($"[SmartAssetOrganizer] Scanned {_scannedAssets.Count} assets under '{_rootFolder}'.");
            }
            catch (System.SystemException ex)
            {
                Debug.LogError($"[SmartAssetOrganizer] Scan failed: {ex.Message}");
            }
        }

        private void EnsureHeuristicTagsForScannedAssets()
        {
            if (_tagDatabase == null)
            {
                _tagDatabase = TagDatabase.FindOrCreateAsset();
            }

            bool dbChanged = false;

            foreach (var info in _scannedAssets)
            {
                var entry = _tagDatabase.GetEntryOrNull(info.Guid);

                // If we already have tags for this asset, do not overwrite
                if (entry != null && entry.tags != null && entry.tags.Count > 0)
                    continue;

                // Generate heuristic tags
                var suggested = TaggingHeuristics.SuggestTags(info);
                if (suggested == null || suggested.Count == 0)
                    continue;

                if (entry == null)
                {
                    entry = _tagDatabase.GetOrCreateEntry(info.Guid);
                }

                entry.tags.Clear();
                entry.tags.AddRange(suggested);
                dbChanged = true;
            }

            if (dbChanged)
            {
                EditorUtility.SetDirty(_tagDatabase);
            }
        }

        private void RecalculateDuplicates()
        {
            _duplicateGuids = DuplicateDetector.FindDuplicateGuids(_scannedAssets);
        }

        #endregion

        #region Organization Analysis & Apply

        private void AnalyzeOrganization()
        {
            if (_scannedAssets == null || _scannedAssets.Count == 0)
            {
                Debug.LogWarning("[SmartAssetOrganizer] No scanned assets. Please Scan first.");
                return;
            }

            if (_organizerSettings == null)
            {
                _organizerSettings = OrganizerSettings.FindOrCreateAsset();
            }

            _moveSuggestions.Clear();
            _suggestionByGuid.Clear();

            foreach (var info in _scannedAssets)
            {
                var targetFolder = RuleEngine.GetTargetFolder(_organizerSettings, info, _tagDatabase);
                if (string.IsNullOrEmpty(targetFolder))
                    continue;

                // Only suggest moves if the target folder is different from current folder
                var currentDir = Path.GetDirectoryName(info.Path)?.Replace("\\", "/") ?? "Assets";
                if (string.Equals(currentDir, targetFolder, System.StringComparison.OrdinalIgnoreCase))
                    continue;

                var fileName = Path.GetFileName(info.Path);
                var targetPath = targetFolder.EndsWith("/")
                    ? targetFolder + fileName
                    : targetFolder + "/" + fileName;

                var suggestion = new MoveSuggestion(info, info.Path, targetPath);
                _moveSuggestions.Add(suggestion);
                _suggestionByGuid[info.Guid] = suggestion;
            }

            Debug.Log($"[SmartAssetOrganizer] Analyze complete. Suggestions: {_moveSuggestions.Count}");
            Repaint();
        }

        private void ApplySelectedMoves()
        {
            if (_moveSuggestions.Count == 0)
                return;

            int appliedCount = 0;

            foreach (var suggestion in _moveSuggestions)
            {
                if (!suggestion.IsSelected)
                    continue;

                var toPath = suggestion.ToPath;
                if (string.IsNullOrEmpty(toPath))
                    continue;

                // Make sure the parent folder exists in the AssetDatabase
                EnsureFolderExistsForPath(toPath);

                var error = AssetDatabase.MoveAsset(suggestion.FromPath, toPath);
                if (!string.IsNullOrEmpty(error))
                {
                    Debug.LogError($"[SmartAssetOrganizer] Failed to move '{suggestion.FromPath}' to '{toPath}': {error}");
                    continue;
                }

                appliedCount++;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[SmartAssetOrganizer] Applied {appliedCount} move(s). Rescanning...");

            // Rescan to reflect new paths and clear stale suggestions & duplicates
            ScanAssets();
        }


        private static void EnsureFolderExistsForPath(string assetPath)
        {
            var dir = Path.GetDirectoryName(assetPath)?.Replace("\\", "/");
            if (string.IsNullOrEmpty(dir))
                return;

            // If Unity already knows this folder, nothing to do.
            if (AssetDatabase.IsValidFolder(dir))
                return;

            // Create nested folders starting from "Assets"
            var parts = dir.Split('/');
            if (parts.Length == 0 || parts[0] != "Assets")
                return;

            string current = "Assets";
            for (int i = 1; i < parts.Length; i++)
            {
                var next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }

                current = next;
            }
        }


        #endregion

        #region Tags Utility

        private void ApplyTagsFromText(string guid, string text)
        {
            if (_tagDatabase == null || string.IsNullOrEmpty(guid))
                return;

            var entry = _tagDatabase.GetOrCreateEntry(guid);
            entry.tags.Clear();

            if (!string.IsNullOrEmpty(text))
            {
                var parts = text.Split(',');
                var seen = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
                foreach (var part in parts)
                {
                    var trimmed = part.Trim();
                    if (string.IsNullOrEmpty(trimmed))
                        continue;

                    if (seen.Add(trimmed))
                    {
                        entry.tags.Add(trimmed);
                    }
                }
            }

            EditorUtility.SetDirty(_tagDatabase);
        }

        private static void PingAsset(string guid)
        {
            if (string.IsNullOrEmpty(guid))
                return;

            var path = AssetDatabase.GUIDToAssetPath(guid);
            var obj = AssetDatabase.LoadMainAssetAtPath(path);
            if (obj != null)
            {
                EditorGUIUtility.PingObject(obj);
                Selection.activeObject = obj;
            }
        }

        #endregion
    }
}
