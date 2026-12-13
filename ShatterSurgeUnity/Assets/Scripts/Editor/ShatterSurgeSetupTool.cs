#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ShatterSurge.EditorTools
{
    public static class ShatterSurgeSetupTool
    {
        [MenuItem("Tools/Shatter Surge/Create Playable Scene")]
        public static void CreatePlayableScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            GameObject boot = new GameObject("GameBootstrap");
            boot.AddComponent<GameBootstrap>();

            string scenesDir = "Assets/Scenes";
            if (!Directory.Exists(scenesDir))
            {
                Directory.CreateDirectory(scenesDir);
            }

            string scenePath = "Assets/Scenes/MainScene.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            EditorBuildSettings.scenes = new EditorBuildSettingsScene[]
            {
                new EditorBuildSettingsScene(scenePath, true)
            };

            AssetDatabase.Refresh();
            Debug.Log("[Shatter Surge] Playable MainScene created and added to Build Settings.");
        }

        [MenuItem("Tools/Shatter Surge/Configure Mobile Settings (Portrait 60FPS)")]
        public static void ConfigureMobileSettings()
        {
            PlayerSettings.productName = "Shatter Surge";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;
            QualitySettings.vSyncCount = 0;
            Debug.Log("[Shatter Surge] Mobile portrait & 60FPS defaults configured.");
        }
    }
}
#endif
