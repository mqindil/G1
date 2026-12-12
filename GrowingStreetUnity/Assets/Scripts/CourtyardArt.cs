using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GrowingStreet
{
    public static class CourtyardArt
    {
        static readonly Dictionary<string, Material> Materials = new();
        static readonly Dictionary<string,Texture2D> Surfaces = new();
        static Material template;
        static Texture2D Surface(string name)
        {
            if(!Surfaces.TryGetValue(name,out Texture2D value) || !value)
                Surfaces[name]=value=Resources.Load<Texture2D>("Maadi/"+name);
            return value;
        }

        public static Color ColorOf(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out Color color);
            return color;
        }

        public static Material Paint(string hex) => Finish(hex, null);

        static Material Finish(string hex, string texture)
        {
            string key=texture==null?hex:hex+"/"+texture;
            if(Materials.TryGetValue(key,out var mat) && mat) return mat;
            if (!template) template=Resources.Load<Material>("Art/CourtyardLit");
            mat = template ? new Material(template) : new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.name=key;
            bool metal=hex is "B3A071" or "D7A65B" or "398C89" or "A9BAB8";
            mat.SetFloat("_Metallic",metal ? .47f:0);
            mat.SetFloat("_Smoothness",metal ? .49f:hex=="274856" ? .77f:.13f);
            mat.enableInstancing=true;
            Color color=ColorOf(hex);
            if(texture!=null)
            {
                mat.SetTexture("_BaseMap",Surface(texture));
                if (texture=="Loam") color=hex=="5D4939"?ColorOf("988D89"):Color.white;
                else color=Color.Lerp(color,Color.white,texture=="Cedar" ? .72f:.62f);
                if(texture=="Plaster") mat.SetTextureScale("_BaseMap",new Vector2(3,3));
            }
            mat.color=color;
            Materials[key]=mat;
            return mat;
        }

        static string Detail(string label,bool stone) => label switch
        {
            "Plaster volume" or "Garden wall" or "West boundary" or "East boundary" or "Far boundary" => "Plaster",
            "Soil" or "Soil shoulder" or "Soil rim" or "Recess base" or "Border earth" => "Loam",
            "Cedar beam" or "Cedar post" or "Overhead trellis" or "Door" or "Cedar bench" or "Bark" or
            "Backrest" or "Seat" or "Handle" or "Counter" or "Woven side" or "Woven base" or "Crate" => "Cedar",
            "Stone base" or "Limestone splashback" or "Left stone" or "Right stone" or "Front stone" or
            "Back stone" or "Step" or "Terracotta paver" or "Earth foundation" => "Stone",
            _ => stone ? "Stone" : null
        };

        static readonly Dictionary<PrimitiveType,Mesh> Shapes = new();

        public static Transform Shape(Transform parent, string label, PrimitiveType type, Vector3 p,
            Vector3 scale, string color, bool solid = false, bool masonry = false)
        {
            GameObject item;
            if(solid || !Shapes.TryGetValue(type,out var source) || !source)
            {
                item=GameObject.CreatePrimitive(type);
                Shapes[type]=item.GetComponent<MeshFilter>().sharedMesh;
                if(!solid) item.GetComponent<Collider>().enabled=false;
            }
            else
            {
                item=new GameObject();
                item.AddComponent<MeshFilter>().sharedMesh=source;
                item.AddComponent<MeshRenderer>();
            }
            item.name = label;
            item.transform.SetParent(parent, false);
            item.transform.localPosition = p;
            item.transform.localScale = scale;
            item.GetComponent<Renderer>().sharedMaterial = Finish(color, Detail(label,masonry));
            item.layer = solid ? 0 : 2;
            return item.transform;
        }

        public static Transform Box(Transform parent, string label, float x, float y, float z,
            float w, float h, float d, string color, bool solid = false, bool masonry = false)
            => Shape(parent, label, PrimitiveType.Cube, new Vector3(x, y, z), new Vector3(w, h, d), color, solid, masonry);

        public static Transform Ball(Transform parent, string label, Vector3 p, Vector3 scale, string color)
            => Shape(parent, label, PrimitiveType.Sphere, p, scale, color);

        public static Transform Group(Transform root, string name, Vector3 at)
        {
            var group = new GameObject(name).transform;
            group.SetParent(root, false);
            group.localPosition = at;
            return group;
        }

        public static void Build(Transform root)
        {
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = ColorOf("CBDEEE") * 1.10f;
            RenderSettings.ambientEquatorColor = ColorOf("C8C9BB") * .90f;
            RenderSettings.ambientGroundColor = ColorOf("B69576") * .73f;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = ColorOf("D8E7E6");
            RenderSettings.fogStartDistance = 15;
            RenderSettings.fogEndDistance = 78;
            var light = new GameObject("Afternoon sunlight").AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = ColorOf("FFE6C5");
            light.intensity = 1.06f;
            RenderSettings.sun = light;
            light.shadows = LightShadows.Soft;
            light.shadowStrength = .78f;
            light.shadowBias = .045f;
            light.shadowNormalBias = .30f;
            light.transform.rotation = Quaternion.Euler(44, -35, 0);
            QualitySettings.shadows = ShadowQuality.All;
            QualitySettings.shadowDistance = 23;
            QualitySettings.shadowCascades = 2;
            QualitySettings.antiAliasing = 2;

            var baseSoil=Box(root,"Earth foundation",0,-.25f,2,49,.5f,42,"AD9E88",true);
            baseSoil.GetComponent<Renderer>().sharedMaterial.SetTextureScale("_BaseMap",new Vector2(22,20));
            string[] tiles = { "BCA184", "B59C87", "C7AA8C", "AD9380", "BFA78F" };
            var random = new System.Random(633);
            for (int row = 0; row < 16; row++)
                for (int col = -12; col <= 12; col++)
                {
                    float x = col * .88f + (row % 2) * .44f;
                    var paver = Box(root, "Hand laid courtyard stone", x, .012f, -7.3f + row * .89f,
                        .873f, .024f, .882f, tiles[random.Next(tiles.Length)], masonry: true);
                    paver.localRotation = Quaternion.Euler(0, 180*random.Next(2), 0);
                }
            var terrace = Group(root,"Terrace floor",new Vector3(0,.012f,-.63f)).gameObject.AddComponent<BoxCollider>();
            terrace.size=new Vector3(21.7f,.024f,14.15f);
            House(root, -5.65f, -8.16f, 2, 0);
            House(root, 6.05f, -8.9f, 2, 1);
            for (int i = 0; i < 5; i++)
                House(root, -14.4f + 7.2f * i, -16.4f - (i % 2), 2 + (i % 3 == 0 ? 1 : 0), i + 2);
            GardenGate(root);
            // Continue pavement past the walkable perimeter, under the next streets.
            Box(root,"District ground",0,-.38f,0,157,.29f,157,"BBA388");
            for (int side=-1; side<=1; side+=2)
            {
                Box(root,"Cross street",0,-.083f,side*21.7f,59,.12f,5.7f,"807B70");
                Box(root,"Street extension",side*13.61f,-.083f,0,5.21f,.12f,63,"807B70");
                for (int i=0;i<9;i++)
                {
                    float z=-15+i*3.15f;
                    Box(root,"Boundary pillar",side*23,.93f,z,.62f,1.86f,.56f,"D4B793",true);
                    Box(root,"Pillar cap",side*23,1.87f,z,.71f,.12f,.67f,"EFDBBD");
                }
            }
            Box(root, "West boundary", -23, .78f, -2.85f, .45f, 1.56f, 28.75f, "DCBD99", true);
            Box(root, "East boundary", 23, .78f, -2.85f, .45f, 1.56f, 28.75f, "DCBD99", true);
            Box(root, "Far boundary", 0, .78f, -17, 46, 1.56f, .40f, "DCBD99", true);
            Box(root, "Garden wall", 0, .73f, 11.4f, 46, 1.46f, .45f, "DDBF9D", true);
            for (int i = -11; i <= 11; i++)
                Box(root, "Wall coping", i * 2f, 1.49f, 11.4f, 1.99f, .14f, .62f, "F0D8B3");
            var pergola = Group(root, "Bougainvillea pergola", new Vector3(5.5f, 0, 5));
            foreach (int side in new[] { -1, 1 })
                Box(pergola, "Cedar post", side * 1.35f, 1.23f, 0, .16f, 2.46f, .16f, "967053", true);
            for (int i = 0; i < 9; i++)
            {
                float x = -1.5f + i * .38f;
                Box(pergola, "Overhead trellis", x, 2.43f, 0, .12f, .12f, 1.22f, "AB815B");
            }
            Box(pergola,"Cedar beam",0,2.35f,0,3.4f,.15f,.18f,"906D4A");
            AddGardenDetails(root);
            StreetDetails.Build(root);

            // Merge decorative world meshes by material while keeping physics and animated objects separate.
            BakeBlocks(root);
            new Canopy().Plant(root);
            new MaadiSkyline().Build(root);
        }

        // Bake only the immutable neighborhood. Keep separate blocks for frustum culling.
        static void BakeBlocks(Transform root)
        {
            var blocks=new Dictionary<(Material,int,int),List<CombineInstance>>();
            Matrix4x4 local=root.worldToLocalMatrix;
            foreach(MeshFilter filter in root.GetComponentsInChildren<MeshFilter>())
            {
                if(!filter.sharedMesh || !filter.sharedMesh.isReadable) continue;
                var renderer=filter.GetComponent<MeshRenderer>();
                if(!renderer || !renderer.enabled) continue;
                Vector3 p=filter.transform.position;
                var key=(renderer.sharedMaterial,Mathf.FloorToInt((p.x+6)/12),Mathf.FloorToInt((p.z+6)/12));
                if(!blocks.TryGetValue(key,out var batch)) blocks[key]=batch=new List<CombineInstance>();
                batch.Add(new CombineInstance { mesh=filter.sharedMesh, transform=local*filter.transform.localToWorldMatrix });
                renderer.enabled=false;
                if(filter.GetComponent<Collider>() is Collider solid && solid.enabled)
                {
                    Object.Destroy(renderer);
                    Object.Destroy(filter);
                }
                else if(filter.transform.childCount==0) Object.Destroy(filter.gameObject);
            }
            foreach(var pair in blocks)
            {
                var host=Group(root,"Block / "+pair.Key.Item1.name,Vector3.zero);
                var mesh=new Mesh { name="Street details" };
                int count=0;
                foreach(var part in pair.Value) count+=part.mesh.vertexCount;
                if(count>65535) mesh.indexFormat=IndexFormat.UInt32;
                mesh.CombineMeshes(pair.Value.ToArray(),true,true);
                mesh.UploadMeshData(true);
                host.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
                host.gameObject.AddComponent<MeshRenderer>().sharedMaterial=pair.Key.Item1;
            }
        }

        static void GardenGate(Transform root)
        {
            var gate = Group(root, "Garden entrance", new Vector3(.6f, 0, -6.85f));
            foreach (int side in new[] { -1, 1 })
            {
                Box(gate, "Sandstone pier", side * 1.37f, 1.07f, 0, .43f, 2.14f, .65f,
                    "B68C67", true, true);
                Box(gate, "Low garden wall", side * 2.39f, .64f, 0, 1.56f, 1.28f, .45f,
                    "BF9976", true, true);
                Box(gate, "Stone coping", side * 2.39f, 1.28f, 0, 1.59f, .12f, .57f, "CFAA87");
            }
            for (int i = 0; i <= 12; i++)
            {
                float angle = Mathf.PI * i / 12;
                var stone = Box(gate, "Arch stone", Mathf.Cos(angle) * 1.37f, 2.02f + Mathf.Sin(angle) * 1.37f,
                    0, .46f, .34f, .65f, i % 2 == 0 ? "BB916F" : "C8A17B", masonry: true);
                stone.localRotation = Quaternion.Euler(0, 0, angle * Mathf.Rad2Deg);
            }
        }

        static void AddGardenDetails(Transform root)
        {
            var path = Group(root, "Clay path to the garden", new Vector3(0, 0, 6.4f));
            string[] clay = { "D2936E", "C78763", "DCA17D" };
            for (int row = 0; row < 4; row++)
                for (int col = -3; col <= 3; col++)
                    Box(path, "Terracotta paver", col * .46f, .043f, row * .66f, .435f, .031f, .63f,
                        clay[(row + col + 3) % clay.Length]);

            var bench = Group(root, "Garden bench", new Vector3(5.55f, 0, 5.66f));
            Box(bench, "Seat", 0, .51f, 0, 2.0f, .15f, .60f, "AB7950", true);
            Box(bench, "Backrest", 0, .85f, .29f, 2.0f, .31f, .085f, "B5845B", true);
            foreach (int side in new[] { -1, 1 })
                Box(bench, "Stone bench support", side * .75f, .25f, .015f, .25f, .5f, .51f, "D4B49C", true);

            var hose = Group(root, "Coiled irrigation hose", new Vector3(-5.76f, .052f, 1.58f));
            var line = hose.gameObject.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.sharedMaterial = Paint("476956");
            line.widthMultiplier = .046f;
            line.positionCount = 64;
            for (int point = 0; point < line.positionCount; point++)
            {
                float t = point / 63f;
                float angle = t * 5 * Mathf.PI;
                float radius = Mathf.Lerp(.18f, .44f, t);
                line.SetPosition(point, new Vector3(radius*Mathf.Cos(angle), .025f, radius*Mathf.Sin(angle)));
            }
            var pots = Group(root, "Terracotta pots", new Vector3(-6.38f, 0, 4.13f));
            for (int i = 0; i < 3; i++)
            {
                float x = i * .64f;
                Shape(pots, "Clay planter", PrimitiveType.Cylinder, new Vector3(x, .17f, 0),
                    new Vector3(.43f, .17f, .43f), "B76D53", true);
                Shape(pots, "Glazed rim", PrimitiveType.Cylinder, new Vector3(x, .335f, 0),
                    new Vector3(.48f, .023f, .48f), "D78E70");

            }
        }

        public static void House(Transform scene, float x, float z, int floors, int variant, float yaw=0)
        {
            string[] palette = { "C9A27F", "CDAE8C", "BDA686", "CFB397" };
            string[] shutters = { "52857B", "5D8A83", "66816F", "819A8C" };
            var house = Group(scene, "Maadi villa " + (variant + 1), new Vector3(x, 0, z));
            house.localRotation=Quaternion.Euler(0,yaw,0);
            // Keep sills, doors, balcony rails and physics in the same local frame.
            house.localScale=new Vector3(1.13f,1.18f,1.09f);
            float h = floors * 2.45f;
            string plaster = palette[variant % 4], green = shutters[variant % 4];
            Box(house, "Plaster volume", 0, h / 2, 0, 5.3f, h, 4.0f, plaster, true, true);
            Box(house, "Cornice", 0, h, 0, 5.56f, .22f, 4.26f, "EEDDCA");
            StreetDetails.Facade(house,h,variant);
            StreetDetails.SideWindows(house,floors,green);
            Box(house, "Door", 0, .99f, 2.04f, 1.02f, 1.98f, .09f, green);
            Box(house, "Step", 0, .09f, 2.3f, 1.42f, .18f, .65f, "D0BB9D", true);
            for (int f = 0; f < floors; f++)
            {
                float y = f * 2.45f;
                if (f > 0) Box(house, "Storey trim", 0, y, 2.03f, 5.35f, .13f, .16f, "EEDDCA");
                for (int j = -1; j <= 1; j++)
                {
                    if (f == 0 && j == 0) continue;
                    float wx = j * 1.60f;
                    Box(house, "Window frame", wx, y + 1.38f, 2.06f, 1.03f, 1.20f, .11f, "F3E6CF");
                    Box(house, "Glazing", wx, y + 1.38f, 2.13f, .87f, 1.04f, .035f, "274856");
                    Box(house, "Mullion", wx, y + 1.38f, 2.16f, .036f, 1.0f, .035f, "EAD9BF");
                    foreach (int side in new[] { -1, 1 })
                    {
                        Box(house, "Timber shutter", wx + side * .65f, y + 1.38f, 2.12f, .25f, 1.10f, .085f, green);
                        for (int slat = 0; slat < 5; slat++)
                            Box(house, "Shutter slat", wx + side * .65f, y + .98f + slat * .2f, 2.17f, .23f, .035f, .025f, "425E53");
                    }
                }
                if (f == 0) continue;
                Box(house, "Balcony slab", 0, y + .18f, 2.42f, 2.15f, .18f, .90f, "EAD5B7");
                Box(house, "Balcony rail", 0, y + .91f, 2.84f, 2.1f, .07f, .07f, green);
                for (int i = -4; i <= 4; i++)
                    Box(house, "Baluster", i * .25f, y + .57f, 2.84f, .042f, .66f, .042f, green);
                Box(house,"Flower box",.52f,y+.36f,2.63f,.83f,.23f,.28f,"B06444");
                Box(house,"Sill",0,y+.81f,2.18f,1.17f,.095f,.30f,"F8EAD3");
            }
        }

    }
}
