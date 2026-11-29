using UnityEditor;
using UnityEditor.SceneManagement;

namespace TechLib.EditorTools
{
    /// <summary>Pressing Play in the editor always starts the game from the MainMenu start screen.</summary>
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
