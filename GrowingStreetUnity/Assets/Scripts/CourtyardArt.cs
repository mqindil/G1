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

        internal static Material Finish(string hex, string texture)
        {
            string key=texture==null?hex:hex+"/"+texture;
            if(Materials.TryGetValue(key,out var mat) && mat) return mat;
            if (!template) template=Resources.Load<Material>("Art/CourtyardLit");
            mat = template ? new Material(template) : new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.name=key;
            bool metal=hex is "B3A071" or "D7A65B" or "398C89" or "A9BAB8";
            mat.SetFloat("_Metallic",metal ? .38f:0);
            mat.SetFloat("_Smoothness",metal ? .39f:hex=="274856" ? .61f:
                texture=="Loam" ? .025f:texture=="Plaster" ? .065f:texture=="Cedar" ? .20f:.105f);
            mat.enableInstancing=true;
            Color color=ColorOf(hex);
            if(texture!=null)
            {
                mat.SetTexture("_BaseMap",Surface(texture));
                if (texture=="Loam") color=hex=="5D4939"?ColorOf("A5907F"):Color.white;
                else color=Color.Lerp(color,Color.white,hex=="859564" ? .08f:texture=="Cedar" ? .52f:texture=="Plaster" ? .34f:.56f);
                if(texture=="Plaster") mat.SetTextureScale("_BaseMap",new Vector2(3,3));
            }
            mat.color=color;
            Materials[key]=mat;
            return mat;
        }

        static string Detail(string label,bool stone) => label switch
        {
            "Pilaster" or "Roof parapet" or "Room wall" or "Entry wall" or "Upper rear wall" or "Upper facade" or "Header" or
            "Rear wall" or "Stair wall" or "Stair riser" or
            "Plaster volume" or "Garden wall" or "West boundary" or "East boundary" or "Far boundary" => "Plaster",
            "Soil" or "Soil shoulder" or "Soil rim" or "Recess base" or "Border earth" => "Loam",
            "Dining top" or "Dining leg" or "Stool leg" or "Oak plank" or "Oak tread" or "Oak rail" or "Handrail" or "Family shelf" or
            "Cedar beam" or "Cedar post" or "Overhead trellis" or "Door" or "Cedar bench" or "Bark" or
            "Slat" or "Backrest" or "Seat" or "Handle" or "Counter" or "Woven side" or "Woven base" or "Crate" => "Cedar",
            "Hood" or "Sill" or "Stone counter" or "Stone base" or "Limestone splashback" or "Left stone" or "Right stone" or "Front stone" or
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

        public const float DayIntensity=.94f;

        public static void Build(Transform root)
        {
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = ColorOf("CBDEEE") * 1.10f;
            RenderSettings.ambientEquatorColor = ColorOf("C8C9BB") * .90f;
            RenderSettings.ambientGroundColor = ColorOf("B59884") * .68f;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = ColorOf("D8E7E6");
            RenderSettings.fogStartDistance = 20;
            RenderSettings.fogEndDistance = 92;
            var light = new GameObject("Afternoon sunlight").AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = ColorOf("FFEAD1");
            light.intensity = DayIntensity;
            RenderSettings.sun = light;
            light.shadows = LightShadows.Soft;
            light.shadowStrength = .72f;
            light.shadowBias = .045f;
            light.shadowNormalBias = .30f;
            light.transform.rotation = Quaternion.Euler(44, -35, 0);
            QualitySettings.shadows = ShadowQuality.All;
            QualitySettings.shadowDistance = 23;
            QualitySettings.shadowCascades = 2;
            QualitySettings.antiAliasing = 2;

            var baseSoil=Box(root,"Earth foundation",3.55f,-.25f,0,47.9f,.5f,53,"859564",true);
            baseSoil.GetComponent<Renderer>().sharedMaterial.SetTextureScale("_BaseMap",new Vector2(22,20));
            Limestone.Build(root,Surface("Stone"));
            var terrace = Group(root,"Terrace floor",new Vector3(0,.012f,-.625f)).gameObject.AddComponent<BoxCollider>();
            terrace.size=new Vector3(21.12f,.024f,14.24f);
            var canopy=new Canopy();
            StreetDetails.Build(root,canopy);
            GardenGate(root);
            Box(root,"District ground",0,-.38f,0,157,.29f,157,"577350");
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

            // Merge decorative world meshes by material while keeping physics and animated objects separate.
            canopy.Plant(root);
            BakeBlocks(root);
            CourtyardPot.Arrange(root);
            new MaadiSkyline().Build(root);
        }

        // Bake only the immutable neighborhood. Keep separate blocks for frustum culling.
        internal static void BakeBlocks(Transform root,List<Mesh> owned=null)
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
                owned?.Add(mesh);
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
            var gate = Group(root, "Garden entrance", new Vector3(0, 0, StreetDetails.GateZ));
            foreach (int side in new[] { -1, 1 })
            {
                Box(gate, "Sandstone pier", side * 1.37f, 1.07f, 0, .43f, 2.14f, .65f,
                    "B68C67", true, true);
                Box(gate, "Low garden wall", side<0?-2.25f:2.39f, .64f, 0, side<0?1.28f:1.56f, 1.28f, .45f,
                    "BF9976", true, true);
                Box(gate, "Stone coping", side<0?-2.25f:2.39f, 1.28f, 0, side<0?1.31f:1.59f, .12f, .57f, "CFAA87");
            }
            // Follow the new setback to the house and the east flower bed.
            // These returns close the two shortcuts behind the gate pillars.
            foreach(int side in new[]{-1,1})
            {
                float x=side<0?-2.31f:3.06f;
                float length=side<0?1.16f:1.69f;
                Box(gate,"Garden return",x,.59f,-.225f-length*.5f,.224f,1.18f,length,"BF9976",true,true);
                Box(gate,"Return cap",x,1.217f,-.225f-length*.5f,.254f,.074f,length,"CFAA87");
            }
            Boulevard.Put(gate,"Gate");
            foreach(int side in new[]{-1,1})
                Box(gate,"Frosted lantern",side*1.89f,1.794f,0,.189f,.314f,.189f,"FFE6AD");
            // Short header segments let the boom pass through the actual arch
            // without letting it clip the masonry when looking up from below.
            for(int i=-3;i<=3;i++)
            {
                float a=i*Mathf.PI/7;
                var header=Group(gate,"Arch clearance",
                    new Vector3(1.364f*Mathf.Sin(a),2.09f+1.354f*Mathf.Cos(a),0));
                header.localRotation=Quaternion.Euler(0,0,-a*Mathf.Rad2Deg);
                header.gameObject.AddComponent<BoxCollider>().size=new Vector3(.62f,.487f,.71f);
            }
        }

        static void AddGardenDetails(Transform root)
        {
            var path = Group(root, "Clay path to the garden", new Vector3(0, 0, 6.825f));
            string[] clay = { "D2936E", "C78763", "DCA17D" };
            for (int row = 0; row < 4; row++)
                for (int col = -3; col <= 3; col++)
                    Box(path, "Terracotta paver", col * .46f, .011f, row * .66f, .435f, .026f, .63f,
                        clay[(row + col + 3) % clay.Length]);

            var footing=path.gameObject.AddComponent<BoxCollider>();
            footing.center=new Vector3(0,.012f,.99f);
            footing.size=new Vector3(3.22f,.024f,2.64f);
            var bench = Group(root, "Garden bench", new Vector3(5.55f, .024f, 5.66f));
            Box(bench, "Seat", 0, .51f, 0, 2.0f, .15f, .60f, "AB7950", true);
            Box(bench, "Backrest", 0, .85f, .29f, 2.0f, .31f, .085f, "B5845B", true);
            foreach (int side in new[] { -1, 1 })
                Box(bench, "Stone bench support", side * .75f, .25f, .015f, .25f, .5f, .51f, "D4B49C", true);

            foreach(int side in new[]{-1,1})
                Box(bench,"Back support",.76f*side,.655f,.29f,.069f,.345f,.065f,"906D4A");
            var hose = Group(root, "Coiled irrigation hose", StreetDetails.WaterPoint+new Vector3(.10f,.022f,-.92f));
            var line = hose.gameObject.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.sharedMaterial = Paint("476956");
            line.widthMultiplier = .046f;
            line.positionCount = 64;
            for (int point = 0; point < line.positionCount; point++)
            {
                float t = point / 63f;
                float angle = t * 5 * Mathf.PI;
                float radius = Mathf.Lerp(.12f, .34f, t);
                line.SetPosition(point, new Vector3(radius*Mathf.Cos(angle), .025f, radius*Mathf.Sin(angle)));
            }
        }

        internal static void House(Transform scene,Canopy canopy,float x,float z,int floors,int variant,float yaw=0)
        {
            string[] palette = { "D3986E", "E6CDA1", "B89B81", "E0B2A0" };
            string[] shutters = { "52857B", "5D8A83", "66816F", "819A8C" };
            var house = Group(scene, "Maadi villa " + (variant + 1), new Vector3(x, 0, z));
            house.localRotation=Quaternion.Euler(0,yaw,0);
            // Keep sills, doors, balcony rails and physics in the same local frame.
            house.localScale=new Vector3(1.13f,1.18f,1.09f);
            float h = floors * 2.45f;
            string plaster = palette[variant % 4], green = shutters[variant % 4];
            bool home=x==-StreetDetails.HomeX && z==StreetDetails.VillaZ;
            if(home)
            {
                house.localScale=new Vector3(1.60f,1.18f,1.09f);
                plaster="ECD4AF";
                green="367066";
                Bedroom.Shell(house,plaster,h);
                // Terracotta coping and short overhang above the two original bays.
                Box(house,"Terracotta coping",0,h+.471f,4.19f,5.43f,.074f,.317f,"AF573A");
                for(int tile=-17;tile<=17;tile++)
                    Box(house,"Clay edge",tile*.155f,h+.514f,4.218f,.143f,.047f,.351f,
                        tile%3==0?"C56844":"BB5E3C").localRotation=Quaternion.Euler(8,0,0);
            }
            else Box(house, "Plaster volume", 0, h / 2, 0, 5.3f, h, 4.0f, plaster, true, true);
            Box(house, "Cornice", 0, h, home?.74f:0, 5.56f, .22f, home?7.28f:4.26f, "EEDDCA");
            if(!home) canopy.Balcony(house,floors,variant);
            StreetDetails.Facade(house,h,variant,home);
            if(z==StreetDetails.VillaZ || variant%3==1)
            {
                // Horseshoe fanlight and a pair of limestone collars give the
                // family villas the same arched entry as the garden gate.
                Boulevard.Put(house,"Fanlight");
                foreach(int sign in new[]{-1,1})
                {
                    Box(house,"Capital",sign*.58f,2.024f,2.186f,.24f,.12f,.24f,"EAD5B7");
                    Box(house,"Stone foot",sign*.58f,.31f,2.182f,.21f,.25f,.24f,"C0A384");
                }
            }
            StreetDetails.SideWindows(house,home?1:floors,green);
            if(!home) Box(house, "Door", 0, .99f, 2.04f, 1.02f, 1.98f, .09f, green);
            if(!home) Box(house, "Step", 0, .09f, 2.3f, 1.42f, .18f, .65f, "D0BB9D", true);
            // Window awnings share the market canvas palette and are batched
            // with the fixed facade. Leave the door, footpath and balcony clear.
            if(variant<2 || variant%3==0)
            {
                float awningX=variant%2==0?-1.60f:1.60f;
                for(int strip=-3;strip<=3;strip++)
                {
                    string canvas=strip%2==0?"FFE9BC":variant%2==0?"398C89":"DF863F";
                    Box(house,"Canvas",awningX+.196f*strip,2.075f,2.48f,.196f,.046f,.72f,canvas)
                        .localRotation=Quaternion.Euler(16,0,0);
                    Box(house,"Valance",awningX+.196f*strip,1.924f,2.82f,.196f,.126f,.032f,canvas);
                }
            }
            for (int f = 0; f < (home?1:floors); f++)
            {
                float y = f * 2.45f;
                if (f > 0) Box(house, "Storey trim", 0, y, 2.03f, 5.35f, .13f, .16f, "EEDDCA");
                for (int j = -1; j <= 1; j++)
                {
                    if (f == 0 && j == 0) continue;
                    float wx = j * 1.60f;
                    Box(house, "Window frame", wx, y + 1.38f, 2.06f, 1.03f, 1.20f, .11f, "F3E6CF");
                    Box(house, "Glazing", wx, y + 1.38f, 2.13f, .87f, 1.04f, .035f, "274856");
                    if(Mathf.Abs(x)<10)
                    {
                        Box(house,"Skylight",wx,y+1.722f,2.15f,.854f,.342f,.014f,"4B7278");
                        Box(house,"Crossbar",wx,y+1.545f,2.174f,.89f,.052f,.039f,"EAD9BF");
                    }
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
                for(int side=-1;side<=1;side+=2)
                {
                    Box(house,"Rail return",side*1.025f,y+.91f,2.43f,.064f,.07f,.82f,green);
                    for(int n=0;n<3;n++)
                        Box(house,"Baluster",side*1.025f,y+.57f,2.28f+n*.187f,.04f,.66f,.04f,green);
                }
                Box(house,"Flower box",.52f,y+.37f,2.63f,.83f,.23f,.28f,"B06444");
                Box(house,"Box rim",.52f,y+.483f,2.63f,.89f,.041f,.32f,"CA8051");
                Box(house,"Sill",0,y+.81f,2.18f,1.17f,.095f,.30f,"F8EAD3");
            }
        }

    }
}
