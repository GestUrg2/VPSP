using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

namespace VPSP.EditorTools
{
    public static class VPSPProjectSetup
    {
        [MenuItem("VPSP/Créer la scène prototype")]
        public static void CreatePrototypeScene()
        {
            Directory.CreateDirectory("Assets/Scenes");

            Scene scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene,
                NewSceneMode.Single
            );

            GameObject manager = new GameObject("VPSP Prototype");
            manager.AddComponent<VPSP.Prototype.VPSPPrototypeBootstrap>();

            EditorSceneManager.SaveScene(
                scene,
                "Assets/Scenes/Prototype.unity"
            );

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(
                    "Assets/Scenes/Prototype.unity", true
                )
            };

            Debug.Log("Scène VPSP créée.");
        }
    }
}