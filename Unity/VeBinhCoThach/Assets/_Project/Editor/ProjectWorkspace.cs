using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace VeBinhCoThach.Editor
{
    /// <summary>Starts normal Editor play sessions through the game's entry scene.</summary>
    public static class ProjectWorkspace
    {
        private const string RequestPath = "Library/VeBinhCoThach.OpenMainMenu.request";
        private const string MenuScene = "Assets/_Project/Scenes/MainMenu.unity";
        private const string EntryScene = "Assets/_Project/Scenes/Bootstrap.unity";

        [InitializeOnLoadMethod]
        private static void OnScriptsLoaded()
        {
            ApplyProcessEnvironment();
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
            EditorApplication.delayCall += ConfigurePlayStartScene;
            if (File.Exists(RequestPath))
                EditorApplication.delayCall += OpenRequestedScene;
        }

        private static void ConfigurePlayStartScene()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || Application.isBatchMode) return;
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(EntryScene);
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingEditMode)
            {
                // The Test Runner must enter its own temporary controller scene.
                bool testScene = EditorSceneManager.GetActiveScene().path.StartsWith(
                    "Assets/InitTestScene", System.StringComparison.Ordinal);
                EditorSceneManager.playModeStartScene = Application.isBatchMode || testScene
                    ? null : AssetDatabase.LoadAssetAtPath<SceneAsset>(EntryScene);
            }
            else if (state == PlayModeStateChange.EnteredEditMode)
                ConfigurePlayStartScene();
        }

        // Applies to this Editor and child build processes only, including MCP builds.
        private static void ApplyProcessEnvironment()
        {
            var root = Path.GetFullPath(Path.Combine(Application.dataPath, "../../.."));
            var entries = new[] {
                new[]{"GRADLE_USER_HOME", "gradle"}, new[]{"UPM_CACHE_ROOT", "upm"},
                new[]{"TEMP", "tmp"}, new[]{"TMP", "tmp"}, new[]{"ANDROID_USER_HOME", "android"}
            };
            foreach (var entry in entries)
            {
                var path = Path.Combine(root, ".cache", entry[1]);
                Directory.CreateDirectory(path);
                System.Environment.SetEnvironmentVariable(entry[0], path, System.EnvironmentVariableTarget.Process);
            }
        }

        private static void OpenRequestedScene()
        {
            if (Application.isBatchMode || !File.Exists(RequestPath)) return;
            OpenMainMenu();
        }

        [MenuItem("Ve Binh/Project/Open Main Menu")]
        public static void OpenMainMenu()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            for (int i = 0; i < EditorSceneManager.sceneCount; i++)
            {
                if (!EditorSceneManager.GetSceneAt(i).isDirty) continue;
                Debug.LogWarning("Save the current scene before opening the project's main menu.");
                return;
            }

            EditorSceneManager.OpenScene(MenuScene);
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(MenuScene);
            if (File.Exists(RequestPath)) File.Delete(RequestPath);

            var evidencePath = Path.GetFullPath("../../evidence/Setup/unity-project-opened.json");
            Directory.CreateDirectory(Path.GetDirectoryName(evidencePath));
            File.WriteAllText(evidencePath,
                "{\"status\":\"opened\",\"scene\":\"" + MenuScene +
                "\",\"scope\":\"Unity project foundation\"}");
            Debug.Log("VE_BINH_PROJECT_OPENED: " + MenuScene);
        }
    }
}
