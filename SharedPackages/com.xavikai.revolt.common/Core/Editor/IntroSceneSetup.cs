using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using EscapeRoomRevolt.Core.Flow;

namespace EscapeRoomRevolt.EditorTools
{
    /// <summary>Creates the intro scene that runs before the main menu: company logo, optional cinematic, then the menu.</summary>
    public static class IntroSceneSetup
    {
        private const string Root = "Escape Room Framework/";
        private const string PanelSettingsPath = "Assets/_EscapeRoomTemplate/UI/Toolkit/EscapeRoomPanelSettings.asset";

        [MenuItem(Root + "Setup/Create or Update Intro Scene", priority = 21)]
        public static void CreateIntroScene()
        {
            if (!GameFlowSetup.TryGetActiveScene(out string activePath, out string folder)) return;
            string menuPath = folder + "/MainMenu.unity";
            string introPath = folder + "/Intro.unity";
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(menuPath) == null)
            {
                Debug.LogWarning("[Escape Room Framework] Set up MainMenu in this folder before creating the Intro scene.");
                return;
            }

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(introPath) == null && !CreateIntroContents(introPath)) return;
            GameFlowSetup.ConfigureStartup(menuPath, introPath, activePath);
            if (SceneManager.GetActiveScene().path != introPath) EditorSceneManager.OpenScene(introPath);
            var sequence = Object.FindAnyObjectByType<CutsceneSequence>();
            if (sequence != null) Selection.activeGameObject = sequence.gameObject;
            Debug.Log($"[Escape Room Framework] {introPath} now plays before MainMenu.", sequence);
        }

        private static bool CreateIntroContents(string introPath)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // The camera is what the video step renders onto, so it has to exist even for stills.
            Camera camera = Object.FindAnyObjectByType<Camera>();
            if (camera == null)
            {
                var cameraObject = new GameObject("Main Camera");
                cameraObject.tag = "MainCamera";
                camera = cameraObject.AddComponent<Camera>();
            }
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;

            var host = new GameObject("IntroSequence");
            var sequence = host.AddComponent<CutsceneSequence>();

            var so = new SerializedObject(sequence);
            so.FindProperty("_playOnStart").boolValue = true;
            so.FindProperty("_skippable").boolValue = true;
            so.FindProperty("_panelSettings").objectReferenceValue =
                EscapeRoomRevolt.EditorTools.FrameworkAssetPaths.Load<PanelSettings>(PanelSettingsPath);

            // One empty image step as a placeholder: drop the company logo into it and it works.
            SerializedProperty steps = so.FindProperty("_steps");
            steps.arraySize = 1;
            SerializedProperty first = steps.GetArrayElementAtIndex(0);
            first.FindPropertyRelative("kind").enumValueIndex = (int)CutsceneStepKind.Image;
            first.FindPropertyRelative("duration").floatValue = 2.5f;
            first.FindPropertyRelative("fadeDuration").floatValue = .6f;
            so.ApplyModifiedProperties();

            // When the sequence ends, go to the menu. Added last: applying a stale SerializedObject
            // afterwards would wipe the listener.
            var loader = host.AddComponent<IntroSceneLoader>();
            UnityEventTools.AddVoidPersistentListener(sequence.OnFinished, loader.LoadMainMenu);

            return EditorSceneManager.SaveScene(scene, introPath);
        }
    }
}
