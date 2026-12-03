// Second Opinion - one-time project setup and menu items (editor only).
// On first open it makes Assets/Scenes/Main.unity, adds it to the build, sets Linear colour space,
// and makes sure the classic Input Manager is enabled (the game reads input through it).
#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SecondOpinion.EditorTools
{
    [InitializeOnLoad]
    public static class ProjectSetup
    {
        const string ScenePath = "Assets/Scenes/Main.unity";

        static ProjectSetup()
        {
            EditorApplication.delayCall += FirstRun;
        }

        static void FirstRun()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            FixInputHandling();
            if (File.Exists(ScenePath)) { EnsureInBuild(); OpenIfUntitled(); return; }
            ApplyPlayerSettings();
            CreateScene();
        }

        /// <summary>A fresh clone from GitHub opens on an empty "Untitled" scene: switch to Main so Play is one click.</summary>
        static void OpenIfUntitled()
        {
            var active = EditorSceneManager.GetActiveScene();
            if (!string.IsNullOrEmpty(active.path) || active.isDirty) return;
            EditorSceneManager.OpenScene(ScenePath);
        }

        [MenuItem("Second Opinion/Set up project (scene, settings)")]
        public static void SetupMenu()
        {
            ApplyPlayerSettings();
            FixInputHandling();
            if (!File.Exists(ScenePath)) CreateScene(); else EnsureInBuild();
            EditorUtility.DisplayDialog("Second Opinion", "Project set up. Open Assets/Scenes/Main.unity and press Play.", "OK");
        }

        static void ApplyPlayerSettings()
        {
            PlayerSettings.productName = "Pronto, Dottoressa";
            PlayerSettings.companyName = "eHealth2627 Group 12";
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.defaultScreenWidth = 1920;
            PlayerSettings.defaultScreenHeight = 1080;
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;
        }

        /// <summary>activeInputHandler: 0 = Input Manager (old), 1 = Input System (new), 2 = both.</summary>
        static void FixInputHandling()
        {
            Object[] all = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            if (all == null || all.Length == 0) return;
            SerializedObject so = new SerializedObject(all[0]);
            SerializedProperty p = so.FindProperty("activeInputHandler");
            if (p == null || p.intValue != 1) return;
            p.intValue = 2;
            so.ApplyModifiedProperties();
            AssetDatabase.SaveAssets();
            if (EditorUtility.DisplayDialog("Second Opinion",
                "The game reads keyboard and mouse through the classic Input Manager, so 'Active Input Handling' was set to 'Both'. Unity needs a restart for this to take effect.",
                "Restart now", "Later"))
                EditorApplication.OpenProject(Directory.GetCurrentDirectory());
        }

        static void CreateScene()
        {
            if (EditorSceneManager.GetActiveScene().isDirty) return;
            Directory.CreateDirectory("Assets/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
            EnsureInBuild();
            EditorSceneManager.OpenScene(ScenePath);
            Debug.Log("Second Opinion: created " + ScenePath + ". Press Play to start.");
        }

        static void EnsureInBuild()
        {
            foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes) if (s.path == ScenePath) return;
            var list = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            list.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = list.ToArray();
        }

        [MenuItem("Second Opinion/Open main scene")]
        public static void OpenMain()
        {
            if (!File.Exists(ScenePath)) CreateScene();
            else if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene(ScenePath);
        }

        [MenuItem("Second Opinion/Build Windows (.exe)")]
        public static void BuildWindows()
        {
            if (!File.Exists(ScenePath)) CreateScene();
            EnsureInBuild();
            string outPath = Path.Combine("Builds", "Windows", "ProntoDottoressa.exe");
            Directory.CreateDirectory(Path.GetDirectoryName(outPath));
            BuildPlayerOptions o = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = outPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };
            var report = BuildPipeline.BuildPlayer(o);
            EditorUtility.DisplayDialog("Second Opinion", "Build " + report.summary.result + ".\n" + Path.GetFullPath(outPath), "OK");
            if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded) EditorUtility.RevealInFinder(outPath);
        }

        [MenuItem("Second Opinion/Delete saved game")]
        public static void DeleteSave()
        {
            foreach (string f in new[] { SecondOpinion.SaveSystem.FileName, "second_opinion_save.json" })
            {
                string p = Path.Combine(Application.persistentDataPath, f);
                if (File.Exists(p)) File.Delete(p);
            }
            PlayerPrefs.DeleteKey(SecondOpinion.Progress.Key); PlayerPrefs.DeleteKey("pd_unlocked_day"); PlayerPrefs.Save();
            EditorUtility.DisplayDialog("Second Opinion", "Saved game deleted, and the days are locked again (only Day 0 and Day 1 open).", "OK");
        }
    }
}
#endif
