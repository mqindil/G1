using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    // One continuous skinned mesh per family member, authored by ArtSource/family.py.
    sealed partial class FamilyRig
    {
        static readonly int[] Parents = { -1,0,1, 1,3,4, 1,6,7, 0,9,10, 0,12,13 };
        static readonly string[] Names =
        {
            "Hips","Chest","Head","Left shoulder","Left elbow","Left wrist",
            "Right shoulder","Right elbow","Right wrist","Left hip","Left knee","Left ankle",
            "Right hip","Right knee","Right ankle"
        };
        static Material fabric,kin;
        Mesh nearRelative,farRelative;
        readonly Transform[] joints = new Transform[Names.Length];
        readonly Transform model;
        readonly bool child;
        // Only the skeleton scales. GardenGame adjusts the capsule and eyes
        // independently, keeping the tool socket and world routes in metres.
        float fit=1;
        float Scale=>model.lossyScale.y*fit;
        int[] caneIndices;
        int bodyCount,usingBoth=-1;
        bool caneVisible=true;

        public void FitPupil(int grade)
        {
            DressPupil(grade<=2?"Junior":grade<=4?"Hamza":"Senior");
            FitHeight("Hamza", GardenReach.Crown(grade));
            ResetSteps();
        }

        void FitHeight(string name,float pupilHeight=0)
        {
            float metres=name switch {
                "Hamza"=>pupilHeight>0?pupilHeight:GardenReach.HamzaScale*1.5625f, "Omar"=>1.08f,
                "Grandma"=>1.60f, "Grandpa"=>1.72f, "Vendor"=>1.68f,
                "Neighbour"=>1.66f,
                // Retain the previous Walker crown and parent scale until specified.
                "Walker"=>1.460625f*model.lossyScale.y, _=>0
            };
            if(metres<=0) return;
            fit=metres/((child?1.5625f:1.50f)*model.lossyScale.y);
            joints[0].localScale=Vector3.one*fit;
            SetHipHeight(0);
            // The tool socket and curled fingers must keep their original radius.
            if(name=="Hamza") RightHand.localScale=Vector3.one/fit;
        }

        // Keep all bind weights and UVs. Coarse poses index representative
        // vertices in the same joint and surface, leaving the eyes independent
        // of hair and skin. Swap indices only when crossing a distance band.
        int[] sourceFaces, crowdFaces;
        int crowdBody;
        bool simplified;
        void MakeCrowdLod(Vector3[] points,BoneWeight[] skin,List<Vector3> uv,int[] faces,int caneStart)
        {
            sourceFaces=faces;
            var cells=new Dictionary<(Vector3Int,int,int),int>();
            var remap=new int[points.Length];
            var reduced=new List<int>(faces.Length);
            float size=.016f;
            for(int pass=0;pass<6;pass++)
            {
                cells.Clear();
                reduced.Clear();
                crowdBody=0;
                for(int i=0;i<points.Length;i++)
                {
                    int joint=skin[i].boneIndex0;
                    float cell=joint==2?size*.58f:size;
                    var key=(Vector3Int.RoundToInt(points[i]/cell),joint,(int)uv[i].z);
                    if(!cells.TryGetValue(key,out int first)) cells[key]=first=i;
                    remap[i]=first;
                }
                for(int k=0;k<faces.Length;k+=3)
                {
                    int a=remap[faces[k]],b=remap[faces[k+1]],c=remap[faces[k+2]];
                    if(a==b || b==c || a==c) continue;
                    reduced.Add(a); reduced.Add(b); reduced.Add(c);
                    if(faces[k]<caneStart) crowdBody+=3;
                }
                if(reduced.Count<=9000) break;
                size*=1.36f;
            }
            crowdFaces=reduced.ToArray();
        }

        public void ChooseDetail(Vector3 observer,bool active)
        {
            if(sourceFaces==null || !Skin) return;
            bool low=active && (model.position-observer).sqrMagnitude>(simplified?5.76f:7.29f);
            if(low==simplified) return;
            simplified=low;
            if(nearRelative) Skin.sharedMesh=low?farRelative:nearRelative;
            DisplayIndices();
        }

        void DisplayIndices()
        {
            int[] data=simplified?crowdFaces:sourceFaces;
            int count=caneVisible?data.Length:(simplified?crowdBody:bodyCount);
            Skin.sharedMesh.SetTriangles(data,0,count,0,false);
        }

        public void SettleCane()
        {
            if(caneIndices==null) return;
            bool show=usingBoth!=Time.frameCount;
            if(show!=caneVisible)
            {
                caneVisible=show;
                DisplayIndices();
            }
            if(!show) return;
            float phaseLift=.034f*effort*Mathf.Max(0,Sway);
            Vector3 wrist=model.position+model.rotation*(new Vector3(-.247f,.815f+phaseLift,.129f+.046f*Sway)*Scale);
            Reach(3,wrist,-model.right-model.forward,model.rotation);
        }

        public SkinnedMeshRenderer Skin { get; }
        public Transform Chest => joints[1];
        public Transform Head => joints[2];
        public Transform LeftArm => joints[3];
        public Transform RightArm => joints[6];
        public Transform LeftHand => joints[5];
        public Transform RightHand => joints[8];

        // The cutaway borrows immutable skin data only. Its poses, bones and
        // lifetime are independent from the actor following a street route.
        public FamilyRig(Transform parent,FamilyRig source)
        {
            model=parent;
            child=source.child;
            var src=source.Skin;
            Skin=parent.gameObject.AddComponent<SkinnedMeshRenderer>();
            var mesh=src.sharedMesh;
            var bind=mesh.bindposes;
            if(bind.Length!=joints.Length)
                throw new InvalidDataException("Unexpected joint count in "+mesh.name);
            Skin.sharedMaterial=src.sharedMaterial;
            Skin.quality=src.quality;
            for(int i=0;i<joints.Length;i++)
            {
                joints[i]=Group(i==0?parent:joints[Parents[i]],Names[i],Vector3.zero);
                joints[i].position=parent.TransformPoint(bind[i].inverse.MultiplyPoint3x4(Vector3.zero));
            }
            Skin.bones=joints;
            Skin.rootBone=joints[0];
            // A live cutaway renderer must have its own complete bone array
            // before Unity can evaluate the shared mesh or its bounds.
            Skin.sharedMesh=mesh;
            Skin.localBounds=src.localBounds;
            EyeCentre(source.eyeCentre);
            FitHeight(src.sharedMesh.name,source.Scale*1.5625f);
            ResetPose();
        }

        public FamilyRig(Transform parent, string name)
        {
            model = parent;
            child=name is "Hamza" or "Omar";
            var mesh=ReadSuit(name,name=="Neighbour"?"Walker":name);
            if (!fabric)
            {
                fabric = new Material(Resources.Load<Shader>("Maadi/Family"));
                fabric.SetTexture("_Cloth", Resources.Load<Texture2D>("Maadi/Textiles"));
                fabric.SetTexture("_Faces",Resources.Load<Texture2D>("Maadi/Faces"));
                fabric.SetTexture("_Smile",Resources.Load<Texture2D>("Maadi/FacesSmile"));
            }
            var skin = parent.gameObject.AddComponent<SkinnedMeshRenderer>();
            Skin=skin;
            skin.quality = SkinQuality.Bone2;
            skin.sharedMesh = mesh;
            skin.sharedMaterial = fabric;
            if(name=="Hamza")
            {
                skin.sharedMaterial=new Material(fabric);
                skin.sharedMaterial.SetTexture("_Faces",Resources.Load<Texture2D>("Maadi/Pupil"));
                skin.sharedMaterial.SetTexture("_Smile",Resources.Load<Texture2D>("Maadi/PupilSmile"));
                suit=name;
            }
            else if(nearRelative)
            {
                if(!kin)
                {
                    kin=new Material(fabric);
                    kin.SetTexture("_Faces",Resources.Load<Texture2D>("Maadi/Kin"));
                kin.SetTexture("_Smile",Resources.Load<Texture2D>("Maadi/KinSmile"));
                }
                skin.sharedMaterial=kin;
                farRelative=ReadSuit(name,name+"Far");
            }
            skin.bones = joints;
            skin.rootBone = joints[0];
            EyeCentre(name switch {
                "Hamza"=>88,"Omar"=>93,"Grandma"=>79,"Grandpa"=>86,
                "Walker"=>80,"Neighbour"=>83,_=>82 });
            FitHeight(name);
            skin.localBounds = new Bounds(Vector3.zero,new Vector3(1.95f,1.93f,1.95f));
        }

        string suit;
        static readonly int Expression=Shader.PropertyToID("_Expression");
        MaterialPropertyBlock expressionBlock;
        Vector4 lastPose;
        float eyeCentre;
        void EyeCentre(float pixels)
        {
            eyeCentre=pixels;
            expressionBlock??=new MaterialPropertyBlock();
            expressionBlock.SetFloat("_EyeCentre",1-pixels/256f);
            Skin.SetPropertyBlock(expressionBlock);
        }
        public void DressPupil(string key)
        {
            if(key==suit) return;
            var old=Skin.sharedMesh;
            Skin.sharedMesh=ReadSuit("Hamza",key);
            if(protectedHands) Skin.sharedMesh.colors32=coated;
            suit=key;
            EyeCentre(key.StartsWith("Junior")?92:key.StartsWith("Senior")?82:88);
            Object.Destroy(old);
        }

        public void PupilDetail(int grade,bool distant,int mood,bool emptyHand)
        {
            string key=grade<=2?"Junior":grade<=4?"Hamza":"Senior";
            DressPupil(distant?key+"Far":key);
            if(Skin.sharedMesh.blendShapeCount>4)
            {
                float target=emptyHand?100:0;
                if(Skin.GetBlendShapeWeight(0)!=target) Skin.SetBlendShapeWeight(0,target);
            }
            // Facial weights live on this renderer, including cutscene doubles.
        }

        Mesh ReadSuit(string name,string asset)
        {
            var parent=model;
            var data=Resources.Load<TextAsset>("Maadi/"+asset);
            using var input = new MemoryStream(data.bytes);
            using var gzip = new GZipStream(input, CompressionMode.Decompress);
            using var buffer = new BufferedStream(gzip,32768);
            using var reader = new BinaryReader(buffer);
            (int vertices,int indices) Header()
            {
                if(reader.ReadUInt32()!=0x3153474f || reader.ReadUInt16()!=Names.Length)
                    throw new InvalidDataException("Unknown family rig " + name);
                return (reader.ReadUInt16(),reader.ReadInt32());
            }
            if(name=="Neighbour")
            {
                var first=Header();
                int skip=checked(12*Names.Length+20*first.vertices+2*first.indices);
                var scratch=new byte[4096];
                while(skip>0)
                {
                    int n=reader.Read(scratch,0,Mathf.Min(skip,scratch.Length));
                    if(n==0) throw new EndOfStreamException("Missing pump attendant");
                    skip-=n;
                }
            }
            var (count,indexCount)=Header();
            var bind = new Matrix4x4[joints.Length];
            for (int i = 0; i < joints.Length; i++)
            {
                Transform root = i == 0 ? parent : joints[Parents[i]];
                var point = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
                if(joints[i])
                {
                    // LODs share the same rest pose even mid-stride.
                    bind[i]=Matrix4x4.Translate(-point);
                    continue;
                }
                joints[i] = Group(root, Names[i], Vector3.zero);
                joints[i].position = parent.TransformPoint(point);
                bind[i] = joints[i].worldToLocalMatrix * parent.localToWorldMatrix;
            }

            var positions = new Vector3[count];
            var normals = new Vector3[count];
            var uvs = new List<Vector3>(count);
            var colors = new Color32[count];
            var weights = new BoneWeight[count];
            int caneStart=count;
            for (int i = 0; i < count; i++)
            {
                positions[i] = new Vector3(reader.ReadInt16(),reader.ReadInt16(),reader.ReadInt16()) / 16000f;
                normals[i] = new Vector3(reader.ReadSByte(),reader.ReadSByte(),reader.ReadSByte()).normalized;
                float u = reader.ReadUInt16()/65535f, v = reader.ReadUInt16()/65535f;
                byte r = reader.ReadByte(), g = reader.ReadByte(), b = reader.ReadByte();
                int surface = reader.ReadByte();
                if(name=="Grandpa" && surface==0 && u==1 && v==1 && i<caneStart) caneStart=i;
                uvs.Add(new Vector3(u,v,Mathf.Min(surface,2)));
                colors[i] = new Color32(r,g,b,(byte)(surface < 2 ? 255 : surface-2));
                int a = reader.ReadByte(), other = reader.ReadByte();
                float amount = reader.ReadByte()/255f;
                if (amount > .5f)
                {
                    (a,other) = (other,a);
                    amount = 1-amount;
                }
                weights[i] = new BoneWeight {boneIndex0=a, boneIndex1=other, weight0=1-amount, weight1=amount};
            }
            if(name=="Hamza")
            {
                bare=colors;
                coated=(Color32[])bare.Clone();
                for(int i=0;i<count;i++)
                {
                    int joint=weights[i].boneIndex0;
                    if(joint!=5 && joint!=8) continue;
                    float tone=Mathf.Clamp(colors[i].r/218f,.64f,1);
                    bool palm=positions[i].y>.671f;
                    coated[i]=new Color32((byte)(41*tone),(byte)((palm?132:105)*tone),
                        (byte)((palm?100:86)*tone),255);
                }
            }
            var indices = new int[indexCount];
            for (int i = 0; i < indices.Length; i++) indices[i] = reader.ReadUInt16();
            if(!LegacyPortrait)
                ShapePortrait(name,asset,positions,uvs,colors,ref indices);
            var mesh = new Mesh {name=name, vertices=positions, normals=normals, colors32=colors,
                triangles=indices, bindposes=bind, boneWeights=weights};
            if(name=="Hamza" && !asset.EndsWith("Far"))
            {
                var open=new Vector3[count];
                for(int i=0;i<count;i++)
                {
                    var uv=uvs[i];
                    if(weights[i].boneIndex0!=8 || uv.x<=0 || uv.y<=0) continue;
                    open[i]=new Vector3(uv.x-positions[i].x,uv.y-positions[i].y,0);
                    uvs[i]=Vector3.zero;
                }
                mesh.AddBlendShapeFrame("Rest fingers",100,open,null,null);
            }
            PaintMotion(mesh,uvs,colors);
            mesh.SetUVs(0,uvs);
            // Keep both designed facial grids. Reuse the same rig, material and
            // contiguous cane range when switching without decoding per frame.
            if(name is "Omar" or "Grandma" or "Grandpa")
            {
                int body=0;
                while(body<indices.Length && indices[body]<caneStart) body+=3;
                if(caneStart<count) caneIndices=indices;
                if(!nearRelative)
                {
                    nearRelative=mesh;
                    sourceFaces=indices;
                    bodyCount=body;
                }
                else
                {
                    crowdFaces=indices;
                    crowdBody=body;
                }
                return mesh;
            }
            if(name!="Hamza") MakeCrowdLod(positions,weights,uvs,indices,caneStart);
            if(caneStart<count)
            {
                caneIndices=indices;
                while(bodyCount<indices.Length && indices[bodyCount]<caneStart) bodyCount+=3;
            }
            return mesh;
        }

        // Only the disposable screenshot project changes this for the control.
        static bool LegacyPortrait=>false;

        static void ShapePortrait(string name,string asset,Vector3[] p,List<Vector3> uv,Color32[] color,ref int[] index)
        {
            // The three old street models include disconnected, rigid eye and
            // mouth shells. Drop only those triangles, retaining the original
            // skeleton, skin, beard, headwear, clothes and bind vertex IDs.
            var (start,end,expected)=name switch
            {
                "Vendor"=>(2184,3783,9375), "Walker"=>(2184,3703,11041),
                "Neighbour"=>(6336,8065,13417), _=>(0,0,0)
            };
            if(start>0)
            {
                if(p.Length!=expected) throw new InvalidDataException("Review facial shell boundaries for "+name);
                int write=0;
                for(int t=0;t<index.Length;t+=3)
                {
                    if(index[t]>=start && index[t]<end) continue;
                    index[write++]=index[t];index[write++]=index[t+1];index[write++]=index[t+2];
                }
                System.Array.Resize(ref index,write);
            }
            bool young=asset.StartsWith("Junior"),older=asset.StartsWith("Senior");
            float width=name switch { "Vendor"=>.081f,"Walker"=>-.072f,"Neighbour"=>.048f,
                "Grandma"=>.046f,"Grandpa"=>-.014f,"Omar"=>.115f,_=>older?-.105f:young?.092f:.012f };
            for(int j=0;j<p.Length;j++)
            {
                if(name=="Grandma" && p[j].y>1.30f && p[j].z<-.006f && uv[j].z<.5f && color[j].g>color[j].r)
                {
                    // Clear the crown at the back of the scarf in both LODs.
                    p[j].z-=.009f;
                    p[j].y+=Mathf.Clamp01((p[j].y-1.33f)/.13f)*.006f;
                }
                if(uv[j].z<1.5f) continue;
                float x=Mathf.Abs(Mathf.Repeat(uv[j].x*2,1)-.5f),y=Mathf.Repeat(uv[j].y*2,1);
                // Three separate painted cells. Only move the portrait UVs.
                if(young) uv[j]+=new Vector3(.5f,0,0);
                if(older) uv[j]-=new Vector3(0,.5f,0);
                if(j<start && p[j].z>.052f)
                {
                    float opacity=Mathf.Min((.491f-x)*13,(.997f-y)*15);
                    opacity=Mathf.Min(opacity,Mathf.Min((y-.03f)*10,(p[j].z-.052f)/.0194f));
                    color[j].a=(byte)(255*Mathf.Clamp01(opacity));
                }
                if(color[j].a==0) continue;
                float mask=color[j].a/255f;
                float cheek=Mathf.Exp(-40*(x-.285f)*(x-.285f)-36*(y-.45f)*(y-.45f));
                float jaw=Mathf.Exp(-32*(y-.26f)*(y-.26f));
                float bridge=Mathf.Exp(-160*x*x-43*(y-.523f)*(y-.523f));
                float lip=Mathf.Exp(-36*x*x-145*(y-.277f)*(y-.277f));
                p[j].x*=1+mask*width*(.82f*jaw+.45f*cheek);
                float chin=Mathf.Exp(-55*(y-.13f)*(y-.13f));
                p[j].y+=mask*chin*(older?-.009f:young?.006f:name=="Omar"?.012f:0);
                p[j].z+=mask*((name=="Omar"?.010f:young?.006f:.0035f)*cheek+
                    (name=="Grandpa"?.005f:name=="Omar"?-.0065f:young?-.001f:.002f)*bridge+.0026f*lip);
            }
        }

        // All painted OGS1 portraits share landmarks in a 2x2 atlas. Shape
        // deltas are sparse and confined to the front mask, in bind metres.
        static void PaintMotion(Mesh mesh,List<Vector3> uv,Color32[] colors)
        {
            var delta=new Vector3[uv.Count];
            foreach(string key in new[]{"Smile","Surprise","Worry","Speech"})
            {
                for(int j=0;j<uv.Count;j++)
                {
                    if(uv[j].z<1.5f || colors[j].a==0) continue;
                    float x=Mathf.Repeat(uv[j].x*2,1)-.5f,y=Mathf.Repeat(uv[j].y*2,1);
                    float edge=Mathf.Abs(x);
                    float Mouth(float dx,float dy)=>Mathf.Exp(-dx*dx-dy*dy);
                    float jaw=Mouth(x/.22f,(y-.16f)/.18f);
                    float lip=Mouth((edge-.17f)/.11f,(y-.30f)/.12f);
                    float brow=Mouth((edge-.18f)/.14f,(y-.84f)/.105f);
                    float cheek=Mouth((edge-.28f)/.15f,(y-.48f)/.16f);
                    float sign=Mathf.Sign(x);
                    delta[j]=(colors[j].a/255f)*(key switch {
                        "Smile"=>new Vector3(-sign*.0045f*lip,.005f*lip+.0055f*cheek-.0015f*jaw,.003f*cheek),
                        "Surprise"=>new Vector3(sign*.004f*lip,.0065f*brow-.011f*jaw,.002f*lip),
                        "Worry"=>new Vector3(0,.008f*brow*(1-4.8f*edge)-.0045f*lip,.001f*brow),
                        _=>new Vector3(0,-.013f*jaw,.0035f*lip-.001f*jaw)
                    });
                }
                mesh.AddBlendShapeFrame(key,100,delta,null,null);
            }
        }

        public void Emote(float smile,float surprise,float worry,float talk)
        {
            int slot=Skin.sharedMesh.blendShapeCount-4;
            if(slot<0) return;
            void Weight(int i,float w)
            {
                float value=100*Mathf.Clamp01(w);
                if(Mathf.Abs(Skin.GetBlendShapeWeight(slot+i)-value)>.5f)
                    Skin.SetBlendShapeWeight(slot+i,value);
            }
            Weight(0,smile); Weight(1,surprise); Weight(2,worry); Weight(3,talk);
            var pose=new Vector4(smile,surprise,worry,talk);
            if((pose-lastPose).sqrMagnitude<.000025f) return;
            lastPose=pose;
            expressionBlock??=new MaterialPropertyBlock();
            expressionBlock.SetVector(Expression,pose);
            Skin.SetPropertyBlock(expressionBlock);
        }

        public void ResetPose()
        {
            ResetSteps();
            foreach (var joint in joints) joint.localRotation = Quaternion.identity;
        }

        public void RelaxArms()
        {
            joints[4].localRotation = Quaternion.Euler(-8,0,0);
            joints[7].localRotation = Quaternion.Euler(-8,0,0);
            RightHand.localRotation = LeftHand.localRotation = Quaternion.identity;
        }

        // A small weight transfer over stationary shoes. Keep tool IK last.
        public void Present(float t)
        {
            Idle(t,0);
            float sway=Mathf.Sin(.93f*t);
            float settle=.5f+.5f*Mathf.Sin(t*.77f+.25f);
            // Slight counterbalance on the free side keeps the shoulders out of lockstep.
            LeftArm.localRotation=Quaternion.Euler(8-4*settle,-6,-4-2*settle);
            joints[4].localRotation=Quaternion.Euler(-18-6*settle,4,3);
            LeftHand.localRotation=Quaternion.Euler(8,-14+5*settle,6);
            RightArm.localRotation=Quaternion.Euler(4+2*sway,8,5);
            joints[7].localRotation=Quaternion.Euler(-14+2*sway,-4,-3);
            RightHand.localRotation=Quaternion.Euler(5,12,-7);
            joints[0].localPosition=new Vector3(.018f*sway,.704f-.003f*sway*sway,0)*fit;
            joints[0].localRotation=Quaternion.Euler(0,-2.4f*sway,-1.3f*sway);
            Step(0,model.TransformPoint(new Vector3(-.108f,0,.054f)*fit),0);
            Step(1,model.TransformPoint(new Vector3(.108f,0,-.054f)*fit),0);
        }

        public void Idle(float t, float phase)
        {
            float breath = Mathf.Sin(t*1.84f + phase);
            Chest.localRotation = Quaternion.Euler(-1.2f+breath*.85f,3*Mathf.Sin(.77f*t+phase),-1.5f);
            LeftArm.localRotation = Quaternion.Euler(5+2*breath,0,-3);
            joints[4].localRotation = Quaternion.Euler(-13,0,0);
            RightArm.localRotation = Quaternion.Euler(-3-2*breath,0,3);
            joints[7].localRotation = Quaternion.Euler(-6,0,0);
            LeftHand.localRotation = RightHand.localRotation = Quaternion.identity;
        }

        // Keep the original skinning and individual fingers. A second solid
        // glove around this mesh used to expose skin through the grip.
        Color32[] bare,coated,nearBare,nearCoated;
        Mesh closeGrip;
        bool protectedHands;
        public void SeatedVisitor(float t)
        {
            Idle(t*3,0);
            // Support the pelvis on the cushion, then solve both shoes to the floor.
            SetHipHeight(.447f/fit-.71f);
            for(int i=0;i<2;i++)
                Step(i,model.TransformPoint(new Vector3(i==0?-.108f:.108f,0,i==0?.362f:.313f)),0);
            float ease=Mathf.SmoothStep(0,1,t);
            Chest.localRotation=Quaternion.Euler(17-10*ease,3,0);
            Head.localRotation=Quaternion.Euler(12-16*ease,9+26*ease,0);
            Grip(Chest.TransformPoint(new(.011f,.111f,.139f)),model.rotation*Quaternion.Euler(0,0,-57));
            Reach(3,model.TransformPoint(new(-.124f,.554f,.247f)),-model.right-model.forward,
                model.rotation*Quaternion.Euler(-56,0,0));
        }

        public void ProtectHands(bool wear)
        {
            if(wear==protectedHands || bare==null) return;
            protectedHands=wear;
            Skin.sharedMesh.colors32=wear?coated:bare;
            if(closeGrip) closeGrip.colors32=wear?nearCoated:nearBare;
        }

        // Use the same closed fingers in the near view. Extract the rigid
        // wrist island once on first use, excluding the weighted sleeve.
        public Transform MakeNearHand(Transform socket)
        {
            var src=Skin.sharedMesh;
            var weights=src.boneWeights;
            var vertices=src.vertices;
            var normals=src.normals;
            var lining=new List<Color32>(384);
            var indices=src.triangles;
            var bind=src.bindposes[8];
            var remap=new Dictionary<int,int>();
            var points=new List<Vector3>(384);
            var shades=new List<Color32>(384);
            var ns=new List<Vector3>(384);
            var faces=new List<int>(1900);
            bool Rigid(int id) => weights[id].boneIndex0==8 && weights[id].weight0>.999f;
            int Copy(int id)
            {
                if(remap.TryGetValue(id,out int existing)) return existing;
                remap.Add(id,points.Count);
                points.Add(bind.MultiplyPoint3x4(vertices[id])-HandleSocket);
                ns.Add(normals[id]);
                shades.Add(bare[id]);
                lining.Add(coated[id]);
                return points.Count-1;
            }
            for(int i=0;i<indices.Length;i+=3)
            {
                int a=indices[i],b=indices[i+1],c=indices[i+2];
                if(!Rigid(a) || !Rigid(b) || !Rigid(c)) continue;
                faces.Add(Copy(a)); faces.Add(Copy(b)); faces.Add(Copy(c));
            }
            var grip=new Mesh {name="Hamza near grip"};
            grip.SetVertices(points);
            grip.SetNormals(ns);
            nearBare=shades.ToArray();
            nearCoated=lining.ToArray();
            closeGrip=grip;
            grip.colors32=protectedHands?nearCoated:nearBare;
            grip.SetTriangles(faces,0);
            grip.UploadMeshData(false);
            return StreetMesh.Place(socket,grip,Vector3.zero);
        }

        public static Vector3 Wrist => -HandleSocket;

        // Solve a two-link chain in world space and leave the hand/sole orientation independent.
        void Reach(int start, Vector3 goal, Vector3 pole, Quaternion endRotation)
        {
            Transform root=joints[start], mid=joints[start+1], tip=joints[start+2];
            float a=Vector3.Distance(mid.position,root.position);
            float b=Vector3.Distance(tip.position,mid.position);
            Vector3 delta=goal-root.position;
            Vector3 axis=delta.sqrMagnitude>.000001f?delta.normalized:Vector3.down;
            float length=Mathf.Clamp(delta.magnitude,Mathf.Abs(a-b)+.001f,a+b-.0001f);
            float projection=(a*a-b*b+length*length)/(2*length);
            Vector3 bend=Vector3.ProjectOnPlane(pole,axis).normalized;
            if(bend.sqrMagnitude<.0001f) bend=Vector3.Cross(axis,model.right).normalized;
            Vector3 joint=axis*projection+bend*Mathf.Sqrt(Mathf.Max(0,a*a-projection*projection));
            root.localRotation=mid.localRotation=Quaternion.identity;
            root.rotation=Quaternion.FromToRotation(mid.position-root.position,joint)*root.rotation;
            Vector3 end=root.position+axis*length;
            mid.rotation=Quaternion.FromToRotation(tip.position-mid.position,end-mid.position)*mid.rotation;
            tip.rotation=endRotation;
        }

        public void SetHipHeight(float offset)
        {
            joints[0].localPosition = Vector3.up * ((.71f + offset)*fit);
        }

        public void Step(int leg, Vector3 sole, float pitch)
        {
            float h=Stride.AnkleHeight(pitch,child);
            Reach(9+leg*3,sole+Vector3.up*(h*Scale),model.forward,
                model.rotation*Quaternion.Euler(pitch,0,0));
        }

        // Centre of Hamza's curled fingers in the packed right-wrist bind space.
        static readonly Vector3 HandleSocket=new(GardenReach.SocketX,GardenReach.SocketY,GardenReach.SocketZ);

        Transform rightSocket,leftSocket;
        Transform ToolSocketR=>rightSocket?rightSocket:
            rightSocket=Group(RightHand,"ToolSocket_R",HandleSocket);
        Transform ToolSocketL=>leftSocket?leftSocket:
            leftSocket=Group(LeftHand,"ToolSocket_L",new Vector3(.012f,-.064f,.015f));

        public void SupportCan(Vector3 brace,Quaternion tilt,float weight)
        {
            // Keep the left elbow out. Blend back to the free arm before the
            // handle goes beyond reach, or when a basket occupies this hand.
            var rotation=tilt*Quaternion.Euler(22,-14,8);
            var wrist=brace-rotation*(ToolSocketL.localPosition*LeftHand.lossyScale.y);
            float reach=Vector3.Distance(LeftArm.position,joints[4].position)
                +Vector3.Distance(joints[4].position,LeftHand.position);
            weight*=Mathf.InverseLerp(reach+.012f,reach-.028f,Vector3.Distance(wrist,LeftArm.position));
            if(weight<=0) return;
            var start=LeftArm.localRotation;
            var elbow=joints[4].localRotation;
            var palm=LeftHand.localRotation;
            Reach(3,wrist,-model.right-model.forward*.54f-Vector3.up*.46f,rotation);
            LeftArm.localRotation=Quaternion.Slerp(start,LeftArm.localRotation,weight);
            joints[4].localRotation=Quaternion.Slerp(elbow,joints[4].localRotation,weight);
            LeftHand.localRotation=Quaternion.Slerp(palm,LeftHand.localRotation,weight);
        }

        public void PushBar(Transform trolley)
        {
            usingBoth=Time.frameCount;
            // The horizontal bar runs along the hands' curled finger axes.
            Quaternion turn=trolley.rotation*Quaternion.Euler(0,180,0);
            for(int side=-1;side<=1;side+=2)
            {
                Vector3 centre=trolley.TransformPoint(new Vector3(-side*.187f,.94f,GardenGame.HandleDepth));
                Quaternion wrist=turn*Quaternion.Euler(-43,90*side,0);
                var socket=new Vector3(side*HandleSocket.x,HandleSocket.y,HandleSocket.z);
                Reach(side==1?6:3,centre-wrist*(socket*Scale),
                    model.right*(side*.61f)-model.forward*.54f-Vector3.up,wrist);
            }
        }

        public Vector3 Grip(Vector3 point, Quaternion rotation)
        {
            Reach(6, point - rotation*(ToolSocketR.localPosition*RightHand.lossyScale.y),
                model.right*.36f-model.forward-Vector3.up*.46f, rotation);
            return ToolSocketR.position;
        }
    }
}
