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
                texture=="Loam" ? .025f:(texture=="Plaster" || texture=="UpperPlaster") ? .065f:texture=="Cedar" ? .20f:.105f);
            mat.enableInstancing=true;
            Color color=ColorOf(hex);
            if(texture!=null)
            {
                mat.SetTexture("_BaseMap",Surface(texture=="Loam"?"Sienna":texture=="UpperPlaster"?"Plaster":texture));
                if (texture=="Loam") color=hex=="5D4939"?ColorOf("815C53"):ColorOf("CDB799");
                else color=Color.Lerp(color,Color.white,hex=="859564" ? .08f:texture=="Cedar" ? .52f:(texture=="Plaster" || texture=="UpperPlaster") ? .34f:.56f);
                if((texture=="Plaster" || texture=="UpperPlaster")) mat.SetTextureScale("_BaseMap",new Vector2(3,3));
            }
            mat.color=color;
            Materials[key]=mat;
            return mat;
        }

        static string Detail(string label,bool stone) => label switch
        {
            "Upper rear wall" or "Upper return" or "Bedroom partition" or "Entry jamb" or
            "Apron" or "Balcony fascia" or "Upper skirting" or "Villa parapet" or "Villa cornice" or
            "Porch roof" or "Ceiling" or "Room wall" => "UpperPlaster",
            "Lintel" when stone => "UpperPlaster",
            "Pilaster" or "Roof parapet" or "Upper facade" or "Entry wall" or "Header" or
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
        static Mesh bead;
        static Mesh Bead()
        {
            if(bead) return bead;
            var points=new List<Vector3>();
            var indices=new List<int>();
            for(int j=0;j<=5;j++)
            for(int i=0;i<9;i++)
            {
                var angle=Quaternion.Euler(90-j*36,i*40,0);
                points.Add(angle*Vector3.forward*.5f);
                if(j==0) continue;
                int k=j*9+i, n=j*9+(i+1)%9;
                indices.Add(k-9); indices.Add(n-9); indices.Add(k);
                indices.Add(n-9); indices.Add(n); indices.Add(k);
            }
            bead=new Mesh {name="Small round details"};
            bead.SetVertices(points);
            bead.SetTriangles(indices,0);
            bead.RecalculateNormals();
            bead.uv=new Vector2[points.Count];
            return bead;
        }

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
            if(type==PrimitiveType.Sphere && !solid && scale.sqrMagnitude<.55f)
                item.GetComponent<MeshFilter>().sharedMesh=Bead();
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

        public const float DayIntensity=1f;

        public static void Build(Transform root,System.Action<MeshFilter,Mesh> prepareMap=null)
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
            QualitySettings.shadowDistance = 28;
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
            canopy.Plant(root,prepareMap);
            BakeBlocks(root,painted:true,prepareMap:prepareMap);
            CourtyardPot.Arrange(root);
            new MaadiSkyline().Build(root);
        }

        // Bake only the immutable neighborhood. Keep separate blocks for frustum culling.
        static Material trim;
        internal static void BakeBlocks(Transform root,List<Mesh> owned=null,bool painted=false,System.Action<MeshFilter,Mesh> prepareMap=null)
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
                if(filter.TryGetComponent<Collider>(out var solid) && solid && solid.enabled)
                {
                    Object.Destroy(renderer);
                    Object.Destroy(filter);
                }
                else if(filter.transform.childCount==0) Object.Destroy(filter.gameObject);
            }
            // Static swatches share one page per culling cell. Leave emissive
            // windows, lanterns and all movable or interactive pieces independent.
            var pages=new Dictionary<(int,int),List<CombineInstance>>();
            foreach(var pair in blocks)
            {
                var mat=pair.Key.Item1;
                var mesh=new Mesh { name="Street details" };
                owned?.Add(mesh);
                int count=0;
                foreach(var part in pair.Value) count+=part.mesh.vertexCount;
                if(count>65535) mesh.indexFormat=IndexFormat.UInt32;
                mesh.CombineMeshes(pair.Value.ToArray(),true,true);
                if(!painted || !Materials.ContainsKey(mat.name))
                {
                    Publish(mesh,mat);
                    continue;
                }

                var cell=(pair.Key.Item2,pair.Key.Item3);
                if(!pages.TryGetValue(cell,out var list)) pages[cell]=list=new();
                var ink=ColorOf(mat.name.Split('/')[0]);
                ink.a=mat.name=="FFE6AD"?.12f:mat.name=="274856"?.22f:mat.name.EndsWith("/Cedar")?.33f:mat.name.EndsWith("/UpperPlaster")?.78f:mat.name.EndsWith("/Plaster")?.67f:
                    mat.name.Contains("/")?1:0;
                var pos=mesh.vertices;
                var accents=new Color32[pos.Length];
                for(int i=0;i<pos.Length;i++)
                {
                    Vector3 w=root.TransformPoint(pos[i]);
                    float y=w.y>.024f+Bedroom.Rise-.02f?w.y-Bedroom.Upstairs.y:w.y-.024f;
                    float ao=Mathf.Lerp(.8f,1,Mathf.SmoothStep(0,1,Mathf.Abs(y)*3));
                    accents[i]=new Color(ink.r*ao,ink.g*ao,ink.b*ao,ink.a);
                }
                mesh.colors32=accents;
                list.Add(new CombineInstance {mesh=mesh,transform=Matrix4x4.identity});
            }
            foreach(var page in pages.Values)
            {
                if(!trim)
                {
                    trim=new Material(Resources.Load<Shader>("Maadi/Trim")) {name="Painted trim"};
                    trim.SetTexture("_Wood",Surface("Cedar"));
                    trim.SetTexture("_Wall",Surface("Plaster"));
                    trim.SetTexture("_Stone",Surface("Stone"));
                }
                var combined=new Mesh {name="Painted blocks"};
                int vertices=0;
                foreach(var piece in page) vertices+=piece.mesh.vertexCount;
                if(vertices>65535) combined.indexFormat=IndexFormat.UInt32;
                combined.CombineMeshes(page.ToArray(),true,false);
                foreach(var piece in page) Object.Destroy(piece.mesh);
                Publish(combined,trim);
            }

            void Publish(Mesh mesh,Material material)
            {
                var host=Group(root,"Block / "+material.name,Vector3.zero);
                var filter=host.gameObject.AddComponent<MeshFilter>();

                filter.sharedMesh=mesh;
                host.gameObject.AddComponent<MeshRenderer>().sharedMaterial=material;
                if(material==trim) prepareMap?.Invoke(filter,mesh);
                mesh.UploadMeshData(true);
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
                float length=StreetDetails.GateZ-.225f-(side<0?-6.975f:-7.505f);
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
                    GardenJoinery.Piece(path,new Vector3(col*.46f,.009f,row*.66f),new Vector3(.45f,.03f,.648f),
                        clay[(row+col+3)%clay.Length],"Stone");
            var footing=path.gameObject.AddComponent<BoxCollider>();
            footing.center=new Vector3(0,.012f,.99f);
            footing.size=new Vector3(3.22f,.024f,2.64f);
            var bench = Group(root, "Garden bench", new Vector3(5.55f, .024f, 5.66f));
            GardenJoinery.Bench(bench);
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
            string[] palette = { "E0C59E", "E6CDA1", "D5C4A9", "EBD6B9" };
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
                plaster="DFC8AA";
                green="247A74";
                Bedroom.Shell(house,plaster,h);
                // Terracotta coping and short overhang above the two original bays.
                Box(house,"Terracotta coping",0,h+.471f,4.19f,5.43f,.074f,.317f,"AF573A");
                for(int tile=-17;tile<=17;tile++)
                    Box(house,"Clay edge",tile*.155f,h+.514f,4.218f,.143f,.047f,.351f,
                        tile%3==0?"C56844":"BB5E3C").localRotation=Quaternion.Euler(8,0,0);
            }
            else Box(house, "Plaster volume", 0, h / 2, 0, 5.3f, h, 4.0f, plaster, true, true);
            Box(house, home?"Villa cornice":"Cornice", 0, h, home?.74f:0, 5.56f, .22f, home?7.28f:4.26f, "EEDDCA");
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
            // Fabric awnings identify the market. Reuse one section per
            // floor, with an open or masonry balcony facing the street.
            if(home) Boulevard.Put(house,"Porch");
            for(int f=0;f<(home?1:floors);f++)
            {
                Vector3 baseAt=Vector3.up*(2.45f*f);
                Boulevard.Put(house,!home && (variant+f)%3==0?"Sunshade":"Shutters").localPosition=baseAt;
                if(f==0) continue;
                Box(house,"Storey trim",0,baseAt.y,2.03f,5.35f,.13f,.16f,"EEDDCA");
                Boulevard.Put(house,variant%2==0?"Loggia":"Veranda").localPosition=baseAt;
            }
        }

    }
}
