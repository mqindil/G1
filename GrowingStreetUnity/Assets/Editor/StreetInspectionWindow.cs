using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// The scenario applies to one Play session. Keep normal profiles untouched.
sealed class StreetInspectionWindow : EditorWindow
{
    GrowingStreet.GardenGame.Inspection scenario=GrowingStreet.GardenGame.Inspection.LobbyPlay;
    int step=1;

    [MenuItem("Growing Street/Inspect Courtyard")]
    static void ShowWindow()=>GetWindow<StreetInspectionWindow>("Street checks");

    void OnGUI()
    {
        scenario=(GrowingStreet.GardenGame.Inspection)EditorGUILayout.EnumPopup("Scene entry",scenario);
        step=EditorGUILayout.IntSlider("Lesson step",step,1,6);
        EditorGUILayout.HelpBox("Temporary save. Automatic Game view capture, F8 to repeat.",MessageType.Info);
        using(new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode ||
            scenario==GrowingStreet.GardenGame.Inspection.Off))
        {
            if(!GUILayout.Button("Inspect in Play Mode")) return;
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene("Assets/Scenes/Courtyard.unity");
            SessionState.SetString("GrowingStreet.Inspect",scenario.ToString());
            SessionState.SetInt("GrowingStreet.Inspect.step",step);
            EditorApplication.EnterPlaymode();
        }
    }
}
