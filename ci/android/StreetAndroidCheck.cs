using System;
using System.IO;
using UnityEngine;
public static class StreetAndroidCheck {
    // Only staged in the disposable checkout. Use the existing diagnostic ID,
    // editor guards, debug signing, asset receipt and ARM64 checks unchanged.
    public static void Build() {
        string project=Path.GetFullPath(Path.Combine(Application.dataPath,".."));
        string revision=File.ReadAllText(Path.Combine(project,".street-export"));
        string output=Path.GetFullPath(Path.Combine(project,"../phone"));
        Directory.CreateDirectory(output);
        Environment.SetEnvironmentVariable("STREET_REVISION",revision);
        Environment.SetEnvironmentVariable("STREET_APK",Path.Combine(output,"Zar3a-"+revision.Substring(0,12)+".apk"));
        StreetEditor.BuildPhone();
    }
}
