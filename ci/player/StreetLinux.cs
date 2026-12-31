using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
public static class StreetLinux {
    public static void Build() {
        if(!Application.isBatchMode || EditorUserBuildSettings.activeBuildTarget!=BuildTarget.StandaloneLinux64)
            throw new System.InvalidOperationException("Linux CI only");
        StreetRenderSetup.SetUp();
        string path=Path.GetFullPath(Path.Combine(Application.dataPath,"../../player/Street.x86_64"));
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes=new[]{"Assets/Scenes/Courtyard.unity"},
            locationPathName=path,
            target=BuildTarget.StandaloneLinux64,
            options=BuildOptions.None,
            extraScriptingDefines=new[]{"ZAR3A_CAPTURE"}
        });
        if(report.summary.result!=BuildResult.Succeeded)
            throw new System.InvalidOperationException("Linux player build failed");
    }
}
