#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;

namespace ProjectSix.Editor
{

/// <summary>
/// Keyboard shortcuts to open scenes directly from the Unity Editor (no Play required).
///
///   Ctrl + Alt + F1  →  Title scene
///   Ctrl + Alt + F2  →  Loading scene
///   Ctrl + Alt + F3  →  MainMenu scene
///   Ctrl + Alt + F4  →  Ingame scene
///
/// Prompts to save unsaved changes before switching.
/// </summary>
public static class SceneShortcuts
{
    private const string k_SceneRoot = "Assets/Scenes/";

    [MenuItem("Tools/Scenes/Title    %&F1", priority = 1)]
    public static void OpenTitle()    => OpenScene("Title");

    [MenuItem("Tools/Scenes/Loading  %&F2", priority = 2)]
    public static void OpenLoading()  => OpenScene("Loading");

    [MenuItem("Tools/Scenes/MainMenu %&F3", priority = 3)]
    public static void OpenMainMenu() => OpenScene("MainMenu");

    [MenuItem("Tools/Scenes/Ingame   %&F4", priority = 4)]
    public static void OpenIngame()   => OpenScene("Ingame");

    private static void OpenScene(string sceneName)
    {
        if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            EditorSceneManager.OpenScene(k_SceneRoot + sceneName + ".unity");
    }
}

} // namespace ProjectSix.Editor
#endif
