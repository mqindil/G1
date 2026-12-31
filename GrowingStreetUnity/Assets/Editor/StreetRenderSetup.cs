using System.Reflection;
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
    const string RendererPath = Folder + "/StreetRenderer.asset";
    const string MaterialPath = "Assets/Resources/Art/CourtyardLit.mat";

    static StreetRenderSetup() => EditorApplication.delayCall += SetUp;

    // URP collects its build assets at int.MinValue + 100.
    public int callbackOrder => int.MinValue;
    public void OnPreprocessBuild(BuildReport report)
    {
        SetUp();
        if (report.summary.platform == BuildTarget.WebGL)
        {
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            PrepareWebGlShaders();
        }
    }

    [MenuItem("Growing Street/Configure URP")]
    internal static void SetUp()
    {
        if (!AssetDatabase.IsValidFolder(Folder))
            AssetDatabase.CreateFolder("Assets", "Rendering");

        var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererPath);
        if (!renderer)
        {
            renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(renderer, RendererPath);
        }
        if (ResourceReloader.ReloadAllNullIn(renderer, UniversalRenderPipelineAsset.packagePath))
            EditorUtility.SetDirty(renderer);

        var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(Folder + "/StreetURP.asset");
        if (!pipeline)
        {
            pipeline = UniversalRenderPipelineAsset.Create(renderer);
            AssetDatabase.CreateAsset(pipeline, Folder + "/StreetURP.asset");
        }

        // Reconcile existing assets as well as clean imports before URP collects variants.
        var settings = new SerializedObject(pipeline);
        void Set(string key, object value)
        {
            var field = settings.FindProperty(key);
            if (field == null) throw new BuildFailedException("Missing URP setting " + key);
            if (value is bool flag) field.boolValue = flag;
            else if (value is float scalar) field.floatValue = scalar;
            else field.intValue = (int)value;
        }
        Set("m_SupportsHDR", false);
        Set("m_MSAA", 2);
        Set("m_RenderScale", 1f);
        Set("m_ShadowDistance", 28f);
        Set("m_ShadowCascadeCount", 2);
        Set("m_Cascade2Split", .35f);
        Set("m_MainLightShadowsSupported", true);
        Set("m_MainLightShadowmapResolution", 1024);
        Set("m_UseSRPBatcher", true);
        Set("m_RequireDepthTexture", false);
        Set("m_RequireOpaqueTexture", false);
        settings.ApplyModifiedPropertiesWithoutUndo();

        // The diagnostic selector swaps assets without mutating the baseline.
        const string mixedPath="Assets/Resources/Art/SliceMixed.asset";
        var mixed=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(mixedPath);
        if(!mixed)
        {
            mixed=Object.Instantiate(pipeline);
            AssetDatabase.CreateAsset(mixed,mixedPath);
        }
        else EditorUtility.CopySerialized(pipeline,mixed);
        var lower=new SerializedObject(mixed);
        lower.FindProperty("m_MainLightShadowmapResolution").intValue=512;
        lower.ApplyModifiedPropertiesWithoutUndo();
        GraphicsSettings.defaultRenderPipeline = pipeline;
        EnsureUrpGlobalSettings();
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

    static void PrepareWebGlShaders()
    {
        var settings = GraphicsSettings.GetSettingsForRenderPipeline<UniversalRenderPipeline>();
        if (!GraphicsSettings.TryGetRenderPipelineSettings<UniversalRenderPipelineRuntimeShaders>(out var runtime) ||
            !GraphicsSettings.TryGetRenderPipelineSettings<UniversalRendererResources>(out var renderer))
            throw new BuildFailedException("URP runtime shader settings are missing from Graphics Settings.");

        runtime.coreBlitPS = RequireShader("Shaders/Utils/CoreBlit.shader");
        runtime.coreBlitColorAndDepthPS = RequireShader("Shaders/Utils/CoreBlitColorAndDepth.shader");
        runtime.blitHDROverlay = RequireShader("Shaders/Utils/BlitHDROverlay.shader");
        runtime.samplingPS = RequireShader("Shaders/Utils/Sampling.shader");
        renderer.copyDepthPS = RequireShader("Shaders/Utils/CopyDepth.shader");
        renderer.cameraMotionVector = RequireShader("Shaders/CameraMotionVectors.shader");
        renderer.stencilDeferredPS = RequireShader("Shaders/Utils/StencilDeferred.shader");

        EditorUtility.SetDirty(settings);
        AssetDatabase.SaveAssetIfDirty(settings);
        Debug.Log("Growing Street: verified URP runtime shader references for WebGL.");
    }

    static Shader RequireShader(string relativePath)
    {
        var shader = AssetDatabase.LoadAssetAtPath<Shader>(
            UniversalRenderPipelineAsset.packagePath + "/" + relativePath);
        if (!shader)
            throw new BuildFailedException("Missing URP shader: " + relativePath);
        return shader;
    }

    static void EnsureUrpGlobalSettings()
    {
        // URP 17 creates and upgrades these settings through its internal Ensure method.
        var type = typeof(UniversalRenderPipelineAsset).Assembly
            .GetType("UnityEngine.Rendering.Universal.UniversalRenderPipelineGlobalSettings");
        var ensure = type?.GetMethod("Ensure", BindingFlags.Static | BindingFlags.NonPublic,
            null, new[] { typeof(bool) }, null);
        ensure?.Invoke(null, new object[] { true });
        if (!GraphicsSettings.GetSettingsForRenderPipeline<UniversalRenderPipeline>())
            throw new BuildFailedException("URP global settings could not be registered.");
    }
}

