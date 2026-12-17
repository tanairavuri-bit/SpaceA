using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

[InitializeOnLoad]
public static class GameProjectBuilder
{
    static GameProjectBuilder(){EditorApplication.delayCall+=EnsureProject;}
    static void EnsureProject(){if(!EditorApplication.isPlayingOrWillChangePlaymode && !File.Exists("Assets/Scenes/MainMenu.unity"))BuildCompleteGame();}
    [MenuItem("Asteroid Defence/Build Complete Game")]
    public static void BuildCompleteGame()
    {
        string[] folders={"Assets/Scenes","Assets/Art/Backgrounds","Assets/Materials","Assets/Prefabs","Assets/Audio","Assets/Scripts"};
        foreach(var f in folders)if(!AssetDatabase.IsValidFolder(f))Directory.CreateDirectory(f);
        CreateScene("MainMenu","MenuBootstrap");
        CreateScene("GameScene","GameBootstrap");
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity",true),new EditorBuildSettingsScene("Assets/Scenes/GameScene.unity",true)};
        PlayerSettings.defaultScreenWidth=1920;PlayerSettings.defaultScreenHeight=1080;PlayerSettings.fullScreenMode=FullScreenMode.FullScreenWindow;PlayerSettings.resizableWindow=false;
        AssetDatabase.SaveAssets();AssetDatabase.Refresh();
        EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        Debug.Log("Asteroid Defence scenes generated. Press Play to launch the PC game.");
    }
    static void CreateScene(string name,string component)
    {
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var go=new GameObject(component);if(component=="MenuBootstrap")go.AddComponent<MenuBootstrap>();else go.AddComponent<GameBootstrap>();
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/"+name+".unity");
    }
}
