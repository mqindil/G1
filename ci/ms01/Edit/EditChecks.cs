using NUnit.Framework;
using UnityEditor;
using UnityEngine;
public class EditChecks {
    [Test] public void ProductionSceneAndAssets() {
        Assert.AreEqual("6000.0.58f2", Application.unityVersion);
        var scenes = EditorBuildSettings.scenes;
        Assert.AreEqual(1, scenes.Length);
        Assert.IsTrue(scenes[0].enabled);
        Assert.AreEqual("Assets/Scenes/Courtyard.unity", scenes[0].path);
        Assert.AreEqual("88178506a6754b978c149681c3af7df4", AssetDatabase.AssetPathToGUID(scenes[0].path));
        foreach(var path in new[]{"Hamza.bytes","Omar.bytes","StoryAR.png","Navigation.png"})
            Assert.IsNotNull(AssetDatabase.LoadMainAssetAtPath("Assets/Resources/Maadi/"+path),path);
    }
}
