using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[InitializeOnLoad]
sealed class StreetRenderSetup : IPreprocessBuildWithReport
{
    const string Folder = "Assets/Rendering";
    const string MaterialPath = "Assets/Resources/Art/CourtyardLit.mat";

    static StreetRenderSetup() => EditorApplication.delayCall += SetUp;

    public int callbackOrder => 0;
    public void OnPreprocessBuild(BuildReport report) => SetUp();

    [MenuItem("Growing Street/Configure URP")]
    internal static void SetUp()
    {
        if (!AssetDatabase.IsValidFolder(Folder))
            AssetDatabase.CreateFolder("Assets", "Rendering");

        var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(Folder + "/StreetURP.asset");
        if (!pipeline)
        {
            const string rendererPath = Folder + "/StreetRenderer.asset";
            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rendererPath);
            if (!renderer)
            {
                renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(renderer, rendererPath);
            }
            pipeline = UniversalRenderPipelineAsset.Create(renderer);
            pipeline.supportsHDR = false;
            pipeline.msaaSampleCount = 2;
            pipeline.shadowDistance = 23f;
            pipeline.shadowCascadeCount = 2;
            AssetDatabase.CreateAsset(pipeline, Folder + "/StreetURP.asset");
        }

        GraphicsSettings.defaultRenderPipeline = pipeline;
        int activeQuality = QualitySettings.GetQualityLevel();
        for (int i = 0; i < QualitySettings.names.Length; i++)
        {
            QualitySettings.SetQualityLevel(i, false);
            QualitySettings.renderPipeline = pipeline;
        }
        QualitySettings.SetQualityLevel(activeQuality, false);

        if (!AssetDatabase.LoadAssetAtPath<Material>(MaterialPath))
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (!shader) throw new BuildFailedException("URP Lit shader could not be loaded.");
            var material = new Material(shader) { enableInstancing = true };
            AssetDatabase.CreateAsset(material, MaterialPath);
        }
        AssetDatabase.SaveAssets();
    }
}
