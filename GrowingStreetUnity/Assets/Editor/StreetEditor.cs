using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;

static class StreetEditor
{
    const string Scene = "Assets/Scenes/Courtyard.unity";

    [MenuItem("Growing Street/Open Courtyard")]
    static void Open() => EditorSceneManager.OpenScene(Scene);

    [MenuItem("Growing Street/Build Android APK")]
    static void BuildAndroid()
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
        {
            EditorUtility.DisplayDialog("Android Build Support",
                "Install Android Build Support, SDK, NDK and OpenJDK for this Editor in Unity Hub.", "OK");
            return;
        }

        string path = EditorUtility.SaveFilePanel("Build Growing Street", "", "GrowingStreet", "apk");
        if (string.IsNullOrEmpty(path)) return;
        ConfigurePlayer();
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "org.greenhabits.growingstreet");
        EditorUserBuildSettings.buildAppBundle = false;
        BuildPlayer(path, BuildTarget.Android);
    }
    [MenuItem("Growing Street/Build WebGL Preview")]
    static void BuildWeb()
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
        {
            EditorUtility.DisplayDialog("Web Build Support",
                "Install Web Build Support for this Editor in Unity Hub.", "OK");
            return;
        }

        string path = EditorUtility.OpenFolderPanel("Select a dedicated folder for the WebGL build", "", "");
        if (string.IsNullOrEmpty(path)) return;
        ConfigurePlayer();
        // Serve the build over a standard local HTTP server without custom encoding headers.
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        BuildPlayer(path, BuildTarget.WebGL);
    }

    static void ConfigurePlayer()
    {
        StreetRenderSetup.SetUp();
        PlayerSettings.productName = "Our Growing Street";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.runInBackground = false;
    }

    static void BuildPlayer(string path, BuildTarget target)
    {
        BuildReport report = BuildPipeline.BuildPlayer(new[] { Scene }, path, target, BuildOptions.None);
        if (report.summary.result == BuildResult.Succeeded)
            EditorUtility.RevealInFinder(path);
        else
            Debug.LogError($"Growing Street {target} build ended with {report.summary.result}.");
    }
}
