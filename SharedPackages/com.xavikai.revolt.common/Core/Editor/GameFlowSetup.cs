#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using EscapeRoomRevolt.Core.Flow;
using EscapeRoomRevolt.Core.Settings;
using EscapeRoomRevolt.UI.Toolkit;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace EscapeRoomRevolt.EditorTools
{
    public static class GameFlowSetup
    {
        private const string Root = "Escape Room Framework/";
        private const string TemplateMainMenuPath = "Assets/_EscapeRoomTemplate/Scenes/MainMenu.unity";
        private const string MenuUxmlPath = "Assets/_EscapeRoomTemplate/UI/Toolkit/EscapeRoomMenu.uxml";
        private const string PanelSettingsPath = "Assets/_EscapeRoomTemplate/UI/Toolkit/EscapeRoomPanelSettings.asset";
        private const string ResourcesFolder = "Assets/_EscapeRoomTemplate/Resources";
        private const string SettingsPath = ResourcesFolder + "/GameFlowSettings.asset";

        [MenuItem(Root + "Setup/Create or Update Main Menu Scene...", priority = 20)]
        public static void CreateMainMenuScene()
        {
            if (!TryGetActiveScene(out string activePath, out string folder)) return;
            string menuPath = folder + "/MainMenu.unity";
            string siblingIntro = folder + "/Intro.unity";
            string introPath = EditorBuildSettings.scenes.Any(s => s.enabled && s.path == siblingIntro)
                ? siblingIntro
                : null;

            GameFlowSettings settings = EnsureSettingsAsset();
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(menuPath) == null)
            {
                string source = AssetDatabase.LoadAssetAtPath<SceneAsset>(settings.MainMenuScene) != null
                    ? settings.MainMenuScene
                    : TemplateMainMenuPath;
                bool created = AssetDatabase.LoadAssetAtPath<SceneAsset>(source) != null
                    ? AssetDatabase.CopyAsset(source, menuPath)
                    : CreateMenuContents(menuPath);
                if (!created)
                {
                    Debug.LogError($"[Escape Room Framework] Could not create {menuPath}.");
                    return;
                }
            }

            ConfigureStartup(menuPath, introPath, activePath);
            if (SceneManager.GetActiveScene().path != menuPath) EditorSceneManager.OpenScene(menuPath);
            var menu = Object.FindAnyObjectByType<UIToolkitMenuController>();
            if (menu != null) Selection.activeGameObject = menu.gameObject;
            Debug.Log($"[Escape Room Framework] Startup menu configured at {menuPath}.", menu);
        }

        private static bool CreateMenuContents(string menuPath)
        {
            VisualTreeAsset visualTree = FrameworkAssetPaths.Load<VisualTreeAsset>(MenuUxmlPath);
            PanelSettings panelSettings = FrameworkAssetPaths.Load<PanelSettings>(PanelSettingsPath);
            if (visualTree == null || panelSettings == null)
            {
                Debug.LogError("[Escape Room Framework] The UI Toolkit menu assets are missing. MainMenu was not created.");
                return false;
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cameraRoot = new GameObject("MainMenuCamera");
            Camera menuCamera = cameraRoot.AddComponent<Camera>();
            menuCamera.clearFlags = CameraClearFlags.SolidColor;
            menuCamera.backgroundColor = new Color(0.008f, 0.012f, 0.012f, 1f);
            menuCamera.cullingMask = 0;
            menuCamera.depth = -100f;
            menuCamera.allowHDR = false;
            menuCamera.allowMSAA = false;
            menuCamera.useOcclusionCulling = false;

            var root = new GameObject("MainMenuUI");
            UIDocument document = root.AddComponent<UIDocument>();
            document.panelSettings = panelSettings;
            document.visualTreeAsset = visualTree;
            document.sortingOrder = 100;
            root.AddComponent<UIToolkitMenuController>();

            return EditorSceneManager.SaveScene(scene, menuPath);
        }

        [MenuItem(Root + "Create/Flow/Objective Manager", priority = 250)]
        public static void CreateObjectiveManager()
        {
            ObjectiveManager existing = Object.FindAnyObjectByType<ObjectiveManager>(FindObjectsInactive.Include);
            if (existing != null)
            {
                Selection.activeGameObject = existing.gameObject;
                EditorGUIUtility.PingObject(existing);
                return;
            }

            var gameObject = new GameObject("ObjectiveManager");
            Undo.RegisterCreatedObjectUndo(gameObject, "Create Objective Manager");
            gameObject.AddComponent<ObjectiveManager>();
            Selection.activeGameObject = gameObject;
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        }

        [MenuItem(Root + "Create/Flow/Game End Trigger", priority = 251)]
        public static void CreateGameEndTrigger()
        {
            var gameObject = new GameObject("GameEndTrigger");
            Undo.RegisterCreatedObjectUndo(gameObject, "Create Game End Trigger");
            var collider = gameObject.AddComponent<BoxCollider>();
            collider.isTrigger = true;
            gameObject.AddComponent<GameEndTrigger>();
            Selection.activeGameObject = gameObject;
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        }

        private static GameFlowSettings EnsureSettingsAsset()
        {
            var existing = Resources.Load<GameFlowSettings>("GameFlowSettings");
            if (existing != null && AssetDatabase.GetAssetPath(existing).StartsWith("Assets/")) return existing;
            if (!AssetDatabase.IsValidFolder(ResourcesFolder))
            {
                if (!AssetDatabase.IsValidFolder("Assets/_EscapeRoomTemplate"))
                    AssetDatabase.CreateFolder("Assets", "_EscapeRoomTemplate");
                AssetDatabase.CreateFolder("Assets/_EscapeRoomTemplate", "Resources");
            }
            GameFlowSettings settings = ScriptableObject.CreateInstance<GameFlowSettings>();
            AssetDatabase.CreateAsset(settings, SettingsPath);
            return settings;
        }

        internal static bool TryGetActiveScene(out string scenePath, out string folder)
        {
            scenePath = null;
            folder = null;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return false;
            scenePath = SceneManager.GetActiveScene().path;
            if (!scenePath.StartsWith("Assets/"))
            {
                Debug.LogWarning("[Escape Room Framework] Open and save your level under Assets before setting up the startup scenes.");
                return false;
            }
            folder = scenePath.Substring(0, scenePath.LastIndexOf('/'));
            return true;
        }

        internal static void ConfigureStartup(string menuPath, string introPath, string activePath)
        {
            GameFlowSettings settings = EnsureSettingsAsset();
            EditorBuildSettingsScene[] previous = EditorBuildSettings.scenes;
            string firstLevel = IsStartupScene(activePath)
                ? previous.FirstOrDefault(s => !IsStartupScene(s.path) && MatchesScene(s.path, settings.FirstGameplayScene))?.path
                : activePath;

            var flow = new SerializedObject(settings);
            flow.FindProperty("_mainMenuScene").stringValue = menuPath;
            if (!string.IsNullOrEmpty(firstLevel)) flow.FindProperty("_firstGameplayScene").stringValue = firstLevel;
            flow.ApplyModifiedProperties();

            var ordered = new List<string>();
            if (!string.IsNullOrEmpty(introPath)) ordered.Add(introPath);
            ordered.Add(menuPath);
            if (!string.IsNullOrEmpty(firstLevel)) ordered.Add(firstLevel);
            EditorBuildSettings.scenes = ordered.Select(path => new EditorBuildSettingsScene(path, true))
                .Concat(previous.Where(s => !IsStartupScene(s.path) && !ordered.Contains(s.path))).ToArray();

            // The desktop release command uses the product scene list directly.
            var product = Resources.Load<ProductConfiguration>("ProductConfiguration");
            if (product != null && AssetDatabase.GetAssetPath(product).StartsWith("Assets/"))
            {
                var config = new SerializedObject(product);
                var desktop = config.FindProperty("_desktopScenes");
                var paths = ordered.Concat(product.DesktopScenes.Where(p => !IsStartupScene(p) && !ordered.Contains(p))).ToArray();
                desktop.arraySize = paths.Length;
                for (int i = 0; i < paths.Length; i++) desktop.GetArrayElementAtIndex(i).stringValue = paths[i];
                config.ApplyModifiedProperties();
            }
            AssetDatabase.SaveAssets();
        }

        private static bool IsStartupScene(string path) => Path.GetFileNameWithoutExtension(path) is "Intro" or "MainMenu";

        private static bool MatchesScene(string path, string nameOrPath) =>
            path == nameOrPath || Path.GetFileNameWithoutExtension(path) == nameOrPath;
    }
}
#endif
