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
        var report=BuildPipeline.BuildPlayer(new[]{"Assets/Scenes/Courtyard.unity"},path,
            BuildTarget.StandaloneLinux64,BuildOptions.Development);
        if(report.summary.result!=BuildResult.Succeeded)
            throw new System.InvalidOperationException("Linux player build failed");
    }
}
