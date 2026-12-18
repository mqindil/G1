using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;

static class StreetEditor
{
    const string Scene = "Assets/Scenes/Courtyard.unity";

    // Called only in the disposable project exported by BuildPhone.py.
    public static void BuildPhone()
    {
        string revision = System.Environment.GetEnvironmentVariable("STREET_REVISION") ?? "";
        string output = System.Environment.GetEnvironmentVariable("STREET_APK");
        if (!Application.isBatchMode || !System.Text.RegularExpressions.Regex.IsMatch(revision, "^[a-f0-9]{40}$") ||
            string.IsNullOrEmpty(output) || !System.IO.Path.IsPathRooted(output) ||
            !System.IO.File.Exists(".street-export") || System.IO.File.ReadAllText(".street-export") != revision)
            throw new System.InvalidOperationException("Use BuildPhone.py on a clean export.");
        if (Application.unityVersion != "6000.0.58f2" || EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android ||
            !BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            throw new System.InvalidOperationException("Expected 6000.0.58f2 with Android support.");
#if !ENABLE_LEGACY_INPUT_MANAGER
        throw new System.InvalidOperationException("Street needs the legacy Input Manager enabled.");
#else
        ConfigurePlayer();
        PlayerSettings.productName = "Growing Street Test";
        // Diagnostics use an independent package ID. Include both the Android
        // version code and source identity on the profile screen.
        int code=checked((int)(System.DateTimeOffset.UtcNow.ToUnixTimeSeconds()-1577836800L));
        PlayerSettings.Android.bundleVersionCode=code;
        PlayerSettings.bundleVersion = code+"."+revision.Substring(0,12);
        var android = UnityEditor.Build.NamedBuildTarget.Android;
        PlayerSettings.SetApplicationIdentifier(android, "com.mqindil.ourgrowingstreet.diagnostics");
        PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;
        PlayerSettings.Android.useCustomKeystore = false;
        EditorUserBuildSettings.buildAppBundle = false;
        BuildReport report = BuildPipeline.BuildPlayer(new[] { Scene }, output, BuildTarget.Android, BuildOptions.Development | BuildOptions.DetailedBuildReport);
        if (report.summary.result != BuildResult.Succeeded)
            throw new System.InvalidOperationException("Android diagnostics build failed. See Editor log.");
        WriteReceipt(report,output+".receipt",revision);
#endif
    }

    static void WriteReceipt(BuildReport report,string pathToReceipt,string revision)
    {
        var packed=new System.Collections.Generic.HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
        foreach(var bundle in report.packedAssets)
            foreach(var item in bundle.contents)
                if(!string.IsNullOrEmpty(item.sourceAssetPath)) packed.Add(item.sourceAssetPath);
        var receipt=new System.Collections.Generic.List<string> { revision, PlayerSettings.bundleVersion, Scene };
        foreach(string resource in new[]{"Hamza.bytes","Omar.bytes","Grandma.bytes","Grandpa.bytes",
            "Walker.bytes","Vendor.bytes","Boulevard.bytes","StoryAR.png","MarketAR.png","Faces.jpg",
            "Textiles.jpg","Stone.jpg","Plaster.jpg","Cedar.jpg","Family.shader","Loam.jpg","Tools.png","Navigation.png","District.jpg","Leaves.png","Clay.bytes","Weather.bytes","Lunch.png"})
        {
            string path="Assets/Resources/Maadi/"+resource;
            if(!packed.Contains(path)) throw new System.InvalidOperationException("Missing build evidence for "+path);
            receipt.Add(path);
        }
        System.IO.File.WriteAllLines(pathToReceipt,receipt);
    }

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
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "com.mqindil.ourgrowingstreet");
        EditorUserBuildSettings.buildAppBundle = false;
        BuildPlayer(path, BuildTarget.Android);
    }
    // BuildPhone.py --web exports an immutable snapshot to a disposable project.
    public static void BuildWeb()
    {
        string revision=System.Environment.GetEnvironmentVariable("STREET_REVISION") ?? "";
        string path=System.Environment.GetEnvironmentVariable("STREET_WEB");
        if(!Application.isBatchMode || revision.Length!=40 ||
            !System.Text.RegularExpressions.Regex.IsMatch(revision,"^[a-f0-9]{40}$") ||
            !System.IO.File.Exists(".street-export") || System.IO.File.ReadAllText(".street-export")!=revision ||
            string.IsNullOrEmpty(path) || !System.IO.Path.IsPathRooted(path) ||
            System.IO.Directory.Exists(path) || System.IO.File.Exists(path))
            throw new System.InvalidOperationException("Use BuildPhone.py --web with a fresh output path.");
        if(Application.unityVersion!="6000.0.58f2" || EditorUserBuildSettings.activeBuildTarget!=BuildTarget.WebGL ||
            !BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL,BuildTarget.WebGL))
            throw new System.InvalidOperationException("Expected 6000.0.58f2 with Web Build Support.");
#if !ENABLE_LEGACY_INPUT_MANAGER
        throw new System.InvalidOperationException("Street needs the legacy Input Manager enabled.");
#else
        ConfigurePlayer();
        PlayerSettings.bundleVersion="web."+revision.Substring(0,12);
        PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Disabled;
        BuildReport report=BuildPipeline.BuildPlayer(new[]{Scene},path,BuildTarget.WebGL,
            BuildOptions.CleanBuildCache | BuildOptions.DetailedBuildReport);
        if(report.summary.result!=BuildResult.Succeeded)
            throw new System.InvalidOperationException("Web build failed. Check Editor.log.");
        WriteReceipt(report,path+".receipt",revision);
#endif
    }

    [MenuItem("Growing Street/Build WebGL Preview")]
    static void PreviewWeb()
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
        {
            EditorUtility.DisplayDialog("Web Build Support",
                "Install Web Build Support for this Editor in Unity Hub.", "OK");
            return;
        }

        string path = EditorUtility.OpenFolderPanel("Select a dedicated folder for the WebGL build", "", "");
        if (string.IsNullOrEmpty(path)) return;
        if(System.IO.Directory.GetFileSystemEntries(path).Length!=0)
        {
            EditorUtility.DisplayDialog("Preview","Select an empty directory to avoid mixing exports.","OK");
            return;
        }
        ConfigurePlayer();
        PlayerSettings.bundleVersion="local-preview";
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
