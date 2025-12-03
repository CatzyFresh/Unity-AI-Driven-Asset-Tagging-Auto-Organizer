// Assets/SmartAssetOrganizer/Editor/Windows/OrganizerSettingsWindow.cs
using UnityEditor;
using UnityEngine;

namespace CatzyFresh.SmartAssetOrganizer
{
    /// <summary>
    /// Editor window for editing OrganizerSettings (organization rules).
    /// This gives users a central place to configure how assets are organized.
    /// </summary>
    public sealed class OrganizerSettingsWindow : EditorWindow
    {
        private const string WindowTitle = "Smart Asset Organizer Settings";

        private OrganizerSettings _settings;
        private SerializedObject _serializedSettings;
        private SerializedProperty _rulesProperty;

        private Vector2 _scroll;

        [MenuItem("Tools/CatzyFresh/Smart Asset Organizer Settings")]
        public static void ShowWindow()
        {
            var window = GetWindow<OrganizerSettingsWindow>();
            window.titleContent = new GUIContent(WindowTitle);
            window.Show();
        }

        internal static void ShowWindowFromMain()
        {
            ShowWindow();
        }

        private void OnEnable()
        {
            _settings = OrganizerSettings.FindOrCreateAsset();
            if (_settings != null)
            {
                _serializedSettings = new SerializedObject(_settings);
                _rulesProperty = _serializedSettings.FindProperty("rules");
            }
        }

        private void OnGUI()
        {
            if (_settings == null)
            {
                EditorGUILayout.HelpBox("OrganizerSettings asset could not be loaded.", MessageType.Error);
                if (GUILayout.Button("Retry"))
                {
                    OnEnable();
                }
                return;
            }

            DrawToolbar();

            EditorGUILayout.Space();

            _scroll = EditorGUILayout.BeginScrollView(_scroll);

            EditorGUILayout.LabelField("Organization Rules", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Rules are evaluated in order. The first enabled rule that matches an asset determines its target folder.\n\n" +
                "You can restrict rules by asset kind, file name, path and a required tag.",
                MessageType.Info);

            EditorGUILayout.Space();

            _serializedSettings.Update();

            if (_rulesProperty != null)
            {
                EditorGUILayout.PropertyField(_rulesProperty, includeChildren: true);
            }
            else
            {
                EditorGUILayout.HelpBox("Rules property not found on OrganizerSettings.", MessageType.Warning);
            }

            if (_serializedSettings.ApplyModifiedProperties())
            {
                EditorUtility.SetDirty(_settings);
            }

            EditorGUILayout.EndScrollView();
        }

        private void DrawToolbar()
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                if (GUILayout.Button("Select Asset", EditorStyles.toolbarButton, GUILayout.Width(100f)))
                {
                    Selection.activeObject = _settings;
                    EditorGUIUtility.PingObject(_settings);
                }

                if (GUILayout.Button("Add Rule", EditorStyles.toolbarButton, GUILayout.Width(80f)))
                {
                    AddNewRule();
                }

                GUILayout.FlexibleSpace();

                if (GUILayout.Button("Reset to Defaults", EditorStyles.toolbarButton, GUILayout.Width(130f)))
                {
                    if (EditorUtility.DisplayDialog(
                        "Reset Rules to Defaults?",
                        "This will replace your current rules with the default set. This cannot be undone (except by version control).",
                        "Reset",
                        "Cancel"))
                    {
                        ResetRulesToDefaults();
                    }
                }
            }
        }

        private void AddNewRule()
        {
            if (_rulesProperty == null)
                return;

            _serializedSettings.Update();

            int index = _rulesProperty.arraySize;
            _rulesProperty.InsertArrayElementAtIndex(index);

            var newElement = _rulesProperty.GetArrayElementAtIndex(index);
            var ruleNameProp = newElement.FindPropertyRelative("ruleName");
            var enabledProp = newElement.FindPropertyRelative("enabled");
            var targetFolderProp = newElement.FindPropertyRelative("targetFolder");
            var createFolderProp = newElement.FindPropertyRelative("createFolderIfMissing");

            if (ruleNameProp != null)
                ruleNameProp.stringValue = "New Rule";

            if (enabledProp != null)
                enabledProp.boolValue = true;

            if (targetFolderProp != null)
                targetFolderProp.stringValue = "Assets";

            if (createFolderProp != null)
                createFolderProp.boolValue = true;

            _serializedSettings.ApplyModifiedProperties();
            EditorUtility.SetDirty(_settings);
        }

        private void ResetRulesToDefaults()
        {
            _settings.ResetToDefaults();
            _serializedSettings = new SerializedObject(_settings);
            _rulesProperty = _serializedSettings.FindProperty("rules");
            EditorUtility.SetDirty(_settings);
        }
    }
}
