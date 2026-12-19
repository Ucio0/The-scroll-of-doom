using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ScrollOfDoom.EditorTools
{
    /// Creates Assets/ScrollOfDoom/Scenes/Main.unity (camera + Bootstrap), adds it to the build settings
    /// and sets the player name/resolution. Runs once automatically when the project is first opened;
    /// use the "Scroll of Doom" menu to run it again.
    [InitializeOnLoad]
    static class SceneSetup
    {
        const string ScenePath = "Assets/ScrollOfDoom/Scenes/Main.unity";
        const string DoneKey = "ScrollOfDoom.SceneSetupDone";

        static SceneSetup()
        {
            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode) return;
                if (File.Exists(ScenePath)) { EnsureBuildSettings(); return; }
                if (SessionState.GetBool(DoneKey, false)) return;
                SessionState.SetBool(DoneKey, true);
                if (IsUntouchedScene()) CreateMainScene();
                else Debug.Log("Scroll of Doom: use the menu Scroll of Doom > Create or Reset Main Scene to create the game scene.");
            };
        }

        static bool IsUntouchedScene()
        {
            var s = EditorSceneManager.GetActiveScene();
            return string.IsNullOrEmpty(s.path) && !s.isDirty;
        }

        [MenuItem("Scroll of Doom/Create or Reset Main Scene")]
        static void CreateFromMenu() => CreateMainScene();

        [MenuItem("Scroll of Doom/Open Main Scene")]
        static void OpenFromMenu()
        {
            if (!File.Exists(ScenePath)) { CreateMainScene(); return; }
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene(ScenePath);
        }

        [MenuItem("Scroll of Doom/Delete Save (PlayerPrefs)")]
        static void DeleteSave()
        {
            PlayerPrefs.DeleteKey(SaveData.Key);
            PlayerPrefs.Save();
            Debug.Log("Scroll of Doom: save deleted. The intro will play again.");
        }

        static void CreateMainScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cam = new GameObject("Main Camera").AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color32(0x14, 0x14, 0x1c, 0xff);
            cam.orthographic = true;
            cam.gameObject.AddComponent<AudioListener>();
            new GameObject("Scroll of Doom Bootstrap").AddComponent<Bootstrap>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EnsureBuildSettings();

            if (PlayerSettings.productName == "unity" || PlayerSettings.productName == "New Unity Project" || PlayerSettings.productName.StartsWith("My project"))
            {
                PlayerSettings.productName = "The Scroll of Doom";
                PlayerSettings.defaultScreenWidth = 1600;
                PlayerSettings.defaultScreenHeight = 900;
                PlayerSettings.runInBackground = true;
            }
            Debug.Log("Scroll of Doom: created " + ScenePath + ". Press Play to start.");
        }

        static void EnsureBuildSettings()
        {
            var scenes = EditorBuildSettings.scenes;
            foreach (var s in scenes) if (s.path == ScenePath) return;
            var list = new System.Collections.Generic.List<EditorBuildSettingsScene>(scenes);
            list.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = list.ToArray();
        }
    }
}
