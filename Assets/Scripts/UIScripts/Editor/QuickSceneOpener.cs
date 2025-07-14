using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;

public class QuickSceneOpener : EditorWindow
{
    [MenuItem("Ninja/Quick Scene Opener")]
    public static void ShowWindow()
    {
        GetWindow<QuickSceneOpener>("Quick Scene Opener");
    }

    [MenuItem("Tools/New Window")]
    public static void OpenMyWindow()
    {
        var window = EditorWindow.CreateWindow<QuickSceneOpener>();
        window.titleContent = new GUIContent("OpenScene");
    }

    private void OnGUI()
    {
        GUILayout.Label("Open Common Scenes", EditorStyles.boldLabel);

        DrawSceneButton("Login");
        DrawSceneButton("Main");
        DrawSceneButton("BackLogin");

        GUILayout.Space(10);
        GUILayout.Label("Run Game", EditorStyles.boldLabel);

        if (GUILayout.Button("Start Game (Login Scene)",GUILayout.Height(30)))
        {
            RunGameFromScene("Login");
        }

        GUILayout.Space(10);
        GUILayout.Label("Editor Control", EditorStyles.boldLabel);

        if (EditorApplication.isPlaying)
        {
            GUILayout.BeginHorizontal();

            if (GUILayout.Button("■ Stop Play Mode", GUILayout.Height(30)))
            {
                EditorApplication.isPlaying = false;
            }

            GUILayout.EndHorizontal();
            if (EditorApplication.isPaused)
            {
                if (GUILayout.Button("▶ Resume"))
                {
                    EditorApplication.isPaused = false;
                }
            }
            else
            {
                if (GUILayout.Button("⏸ Pause"))
                {
                    EditorApplication.isPaused = true;
                }
            }
        }
        else
        {
            GUILayout.Label("Not in Play Mode", EditorStyles.helpBox);
        }
    }

    private void DrawSceneButton(string sceneName)
    {
        GUILayout.BeginHorizontal();

        if (GUILayout.Button($"Open {sceneName}"))
        {
            OpenSceneByName(sceneName);
        }

        if (GUILayout.Button($"Run {sceneName}", GUILayout.Width(100)))
        {
            RunGameFromScene(sceneName);
        }

        GUILayout.EndHorizontal();
    }

    private void OpenSceneByName(string sceneName)
    {
        string[] guids = AssetDatabase.FindAssets($"{sceneName} t:Scene");
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (System.IO.Path.GetFileNameWithoutExtension(path) == sceneName)
            {
                if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                {
                    EditorSceneManager.OpenScene(path);
                }
                return;
            }
        }
        Debug.LogError($"Scene '{sceneName}' not found in project.");
    }

    private void RunGameFromScene(string sceneName)
    {
        string[] guids = AssetDatabase.FindAssets($"{sceneName} t:Scene");
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (System.IO.Path.GetFileNameWithoutExtension(path) == sceneName)
            {
                EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(path);
                EditorApplication.EnterPlaymode();
                return;
            }
        }
        Debug.LogError($"Scene '{sceneName}' not found for Play Mode.");
    }
}
