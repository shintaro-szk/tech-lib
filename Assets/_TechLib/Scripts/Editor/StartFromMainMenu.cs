using UnityEditor;
using UnityEditor.SceneManagement;

namespace TechLib.EditorTools
{
    [InitializeOnLoad]
    static class StartFromMainMenu
    {
        const string MenuScene = "Assets/Scenes/MainMenu.unity";

        static StartFromMainMenu()
        {
            var scene = AssetDatabase.LoadAssetAtPath<SceneAsset>(MenuScene);
            if (scene != null) EditorSceneManager.playModeStartScene = scene;
        }
    }
}
