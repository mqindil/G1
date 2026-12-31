using System.IO;
using System.IO.Compression;
using UnityEngine;
using UnityEngine.Rendering;

namespace GrowingStreet
{
    // The courtyard and both floors are assembled at runtime. Their fixed
    // lightmaps and intermediate irradiance probes use world position instead
    // of per-primitive UV charts. Moving people still receive the realtime sun.
    static class SliceLighting
    {
        public enum Path { Dynamic, Baked, Mixed }
        public static Path Active { get; private set; }
        static Texture3D field;
        static RenderPipelineAsset full, reduced;
        static readonly int Mode=Shader.PropertyToID("_SliceMode");
        static readonly int Hour=Shader.PropertyToID("_SliceHour");

        public static void Set(Path path)
        {
            if(!full) full=GraphicsSettings.defaultRenderPipeline;
            if(path!=Path.Dynamic && !field)
            {
                const int n=160, layers=5;
                byte[] pixels=new byte[n*n*layers*4];
                using var packed=new MemoryStream(Resources.Load<TextAsset>("Maadi/SliceLight").bytes);
                using var stream=new GZipStream(packed,CompressionMode.Decompress);
                for(int i=0;i<pixels.Length;)
                {
                    int count=stream.Read(pixels,i,pixels.Length-i);
                    if(count==0) throw new InvalidDataException("Incomplete slice lighting");
                    i+=count;
                }
                field=new Texture3D(n,n,layers,UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm,
                    UnityEngine.Experimental.Rendering.TextureCreationFlags.None)
                    {wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear};
                field.SetPixelData(pixels,0);
                field.Apply(false,true);
                Shader.SetGlobalTexture("_SliceField",field);
            }
            if(path==Path.Mixed && !reduced)
            {
                reduced=Resources.Load<RenderPipelineAsset>("Art/SliceMixed");
                if(!reduced) throw new InvalidDataException("Missing mixed shadow configuration");
            }
            var asset=path==Path.Mixed?reduced:full;
            if(QualitySettings.renderPipeline!=asset) QualitySettings.renderPipeline=asset;
            Active=path;
            Shader.SetGlobalFloat(Mode,(int)path);
        }

        public static void SetHour(Vector4 mix)=>Shader.SetGlobalVector(Hour,mix);
    }
}
