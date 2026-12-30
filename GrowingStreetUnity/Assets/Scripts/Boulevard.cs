using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using UnityEngine;

namespace GrowingStreet
{
    // ArtSource/boulevard.py emits local, Y-up meshes. Share GPU geometry across
    // every villa, tool selection and camera. Physics stays with the prefab roots.
    static class Boulevard
    {
        static Dictionary<string,Mesh> parts;

        public static Transform Put(Transform parent,string piece)
        {
            if(parts==null || !parts[piece]) parts=ReadKit();
            return StreetMesh.Place(parent,parts[piece],Vector3.zero);
        }

        static Dictionary<string,Mesh> ReadKit()
        {
            var kit=new Dictionary<string,Mesh>();
            using var source=new MemoryStream(Resources.Load<TextAsset>("Maadi/Boulevard").bytes);
            using var gzip=new GZipStream(source,CompressionMode.Decompress);
            using var reader=new BinaryReader(new BufferedStream(gzip,32768));
            if(reader.ReadUInt32()!=0x3144414D) throw new InvalidDataException("Unknown Maadi kit");
            int count=reader.ReadUInt16();
            for(int p=0;p<count;p++)
            {
                string name=reader.ReadString();
                int size=reader.ReadUInt16();
                var indices=new int[reader.ReadInt32()];
                var vertices=new Vector3[size];
                var normals=new Vector3[size];
                var colors=new Color32[size];
                for(int i=0;i<size;i++)
                {
                    vertices[i]=new Vector3(reader.ReadInt16(),reader.ReadInt16(),reader.ReadInt16())*.00025f;
                    // Thin only the old wood grip, tapering into the original
                    // ferrule. The working end, material and scoop tip stay put.
                    if(name=="Scoop" && vertices[i].z<.147f)
                    {
                        float width=Mathf.Lerp(.49f,1,Mathf.InverseLerp(.069f,.147f,vertices[i].z));
                        vertices[i].x*=width;
                        vertices[i].y*=width;
                    }
                    normals[i]=new Vector3(reader.ReadSByte(),reader.ReadSByte(),reader.ReadSByte()).normalized;
                    colors[i]=new Color32(reader.ReadByte(),reader.ReadByte(),reader.ReadByte(),255);
                }
                for(int i=0;i<indices.Length;i++) indices[i]=reader.ReadUInt16();
                var mesh=new Mesh { name=name, vertices=vertices, normals=normals, colors32=colors, triangles=indices };
                // Keep only fixed facade kits readable for the shared street blocks.
                if(name is not ("Shutters" or "Sunshade" or "Loggia" or "Veranda" or "Fanlight" or "Porch"))
                    mesh.UploadMeshData(true);
                kit.Add(name,mesh);
            }
            return kit;
        }
    }
}
