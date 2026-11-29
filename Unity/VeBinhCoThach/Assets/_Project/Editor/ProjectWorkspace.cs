using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace VeBinhCoThach.Editor
{
    /// <summary>Opens the project's entry scene when requested by the local launcher.</summary>
    public static class ProjectWorkspace
    {
        private const string RequestPath = "Library/VeBinhCoThach.OpenMainMenu.request";
        private const string MenuScene = "Assets/_Project/Scenes/MainMenu.unity";

        [InitializeOnLoadMethod]
        private static void OnScriptsLoaded()
        {
            ApplyProcessEnvironment();
            if (File.Exists(RequestPath))
                EditorApplication.delayCall += OpenRequestedScene;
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
