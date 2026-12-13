using System.IO;
using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    // Read once after static batching. All pots share a single painted mesh.
    static class CourtyardPot
    {
        static Mesh clay;
        public static Vector3 Base(int i) => new(-6.38f+i*.64f,.024f,4.13f);
        public static float Scale(int i) => i==1?1.19f:i==2?.83f:.96f;

        static Mesh Load()
        {
            var bytes=Resources.Load<TextAsset>("Maadi/Clay");
            using var input=new BinaryReader(new MemoryStream(bytes.bytes));
            int vertices=input.ReadUInt16(), count=input.ReadUInt16();
            var mesh=new StreetMesh();
            for(int j=0;j<vertices;j++)
            {
                var point=new Vector3(input.ReadInt16(),input.ReadInt16(),input.ReadInt16())*.0001f;
                mesh.Vertex(point,new Color32(input.ReadByte(),input.ReadByte(),input.ReadByte(),255));
            }
            for(int j=0;j<count;j++)
                mesh.Face(input.ReadUInt16(),input.ReadUInt16(),input.ReadUInt16());
            return mesh.Finish("Glazed Nile clay");
        }

        public static void Arrange(Transform scene)
        {
            if(!clay) clay=Load();
            for(int i=0;i<3;i++)
            {
                var item=StreetMesh.Place(scene,clay,Base(i));
                item.localScale=Vector3.one*Scale(i);
                var collider=item.gameObject.AddComponent<CapsuleCollider>();
                collider.center=Vector3.up*.158f;
                collider.radius=.206f;
                collider.height=.412f;
            }
        }
    }
}
