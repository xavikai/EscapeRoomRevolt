#if UNITY_EDITOR
using EscapeRoomRevolt.Core.Settings;
using EscapeRoomRevolt.Systems.Interaction;
using EscapeRoomRevolt.Systems.Puzzle;
using UnityEditor;
using UnityEngine;

namespace EscapeRoomRevolt.EditorTools
{
    public static class GenreFeatureSetup
    {
        private const string Root = "Escape Room Framework/Configuration/";
        private const string SettingsPath = "Assets/_EscapeRoomTemplate/Resources/GenreFeatureSettings.asset";

#if REVOLT_SURVIVAL_INSTALLED
        [MenuItem(Root + "Use Escape Room Profile", priority = 1)]
        public static void UseEscapeRoomProfile() => ApplyProfile(GameGenre.EscapeRoom);

        [MenuItem(Root + "Use Survival Horror Profile", priority = 2)]
        public static void UseSurvivalHorrorProfile() => ApplyProfile(GameGenre.SurvivalHorror);

        [MenuItem(Root + "Use Custom Hybrid Profile", priority = 3)]
        public static void UseCustomHybridProfile() => ApplyProfile(GameGenre.CustomHybrid);
#endif

        [MenuItem(Root + "Select Genre Feature Settings", priority = 10)]
        public static void SelectSettings()
        {
            GenreFeatureSettings settings = EnsureSettings();
            Selection.activeObject = settings;
            EditorGUIUtility.PingObject(settings);
        }

#if REVOLT_SURVIVAL_INSTALLED
        [MenuItem(Root + "Use Escape Room Profile", true)]
        private static bool ValidateEscapeRoomProfile() => SetChecked(GameGenre.EscapeRoom);

        [MenuItem(Root + "Use Survival Horror Profile", true)]
        private static bool ValidateSurvivalHorrorProfile() => SetChecked(GameGenre.SurvivalHorror);

        [MenuItem(Root + "Use Custom Hybrid Profile", true)]
        private static bool ValidateCustomHybridProfile() => SetChecked(GameGenre.CustomHybrid);

        private static void ApplyProfile(GameGenre genre)
        {
            GenreFeatureSettings settings = EnsureSettings();
            Undo.RecordObject(settings, "Change Game Genre Profile");
            settings.SetProfile(genre);
            EditorUtility.SetDirty(settings);
            AssetDatabase.SaveAssets();
            Selection.activeObject = settings;
            EditorGUIUtility.PingObject(settings);
            Debug.Log($"[Escape Room Framework] Project genre set to {genre}. Changes apply on the next Play session.", settings);
        }

        private static bool SetChecked(GameGenre genre)
        {
            GenreFeatureSettings settings = EscapeRoomRevolt.EditorTools.FrameworkAssetPaths.Load<GenreFeatureSettings>(SettingsPath);
            bool selected = settings != null && settings.Genre == genre;
            string item = genre switch
            {
                GameGenre.EscapeRoom => Root + "Use Escape Room Profile",
                GameGenre.SurvivalHorror => Root + "Use Survival Horror Profile",
                _ => Root + "Use Custom Hybrid Profile"
            };
            Menu.SetChecked(item, selected);
            return true;
        }
#endif

        private static GenreFeatureSettings EnsureSettings()
        {
            GenreFeatureSettings settings = EscapeRoomRevolt.EditorTools.FrameworkAssetPaths.Load<GenreFeatureSettings>(SettingsPath);
            if (settings != null) return settings;

            settings = ScriptableObject.CreateInstance<GenreFeatureSettings>();
            AssetDatabase.CreateAsset(settings, SettingsPath);
            AssetDatabase.SaveAssets();
            return settings;
        }
    }

#if !REVOLT_SURVIVAL_INSTALLED
    [CustomEditor(typeof(GenreFeatureSettings))]
    internal sealed class EscapeRoomFeaturesInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            EditorGUILayout.LabelField("Project profile", "Escape Room");
            EditorGUILayout.HelpBox("Use Scene Feature Override to enable the flashlight in a room.", MessageType.Info);
        }
    }

    [CustomEditor(typeof(SceneFeatureOverride))]
    [CanEditMultipleObjects]
    internal sealed class EscapeRoomSceneFeaturesInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            SerializedProperty features = serializedObject.FindProperty("_enabledFeatures");
            const int flashlight = (int)OptionalGameFeature.Flashlight;
            EditorGUI.showMixedValue = features.hasMultipleDifferentValues;
            EditorGUI.BeginChangeCheck();
            bool enabled = EditorGUILayout.Toggle("Flashlight", (features.intValue & flashlight) != 0);
            if (EditorGUI.EndChangeCheck()) features.intValue = enabled ? flashlight : 0;
            EditorGUI.showMixedValue = false;
            serializedObject.ApplyModifiedProperties();
        }
    }

    [CustomEditor(typeof(PuzzleDefinition))]
    [CanEditMultipleObjects]
    internal sealed class EscapeRoomPuzzleDefinitionInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            DrawPropertiesExcluding(serializedObject, "_sanityPenalty");
            serializedObject.ApplyModifiedProperties();
        }
    }

    [CustomEditor(typeof(Door))]
    [CanEditMultipleObjects]
    internal sealed class EscapeRoomDoorInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            DrawPropertiesExcluding(serializedObject, "_enableAdvancedOperations", "_peekFraction",
                "_carefulDuration", "_slamDuration", "_navigationOpenThreshold", "_allowEnemyOperation",
                "_enemyCanBreakLock", "_peekTrigger", "_slamOpenTrigger", "_slamCloseTrigger",
                "_carefulSound", "_slamSound", "_carefulNoiseRadius", "_normalOpenNoiseRadius",
                "_normalCloseNoiseRadius", "_slamNoiseRadius");
            serializedObject.ApplyModifiedProperties();
        }
    }
#endif
}
#endif
