using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        // The live map has a fixed bearing. Cull back faces of static street
        // blocks once while their vertices are readable, retaining UVs and paint.
        // Pan and zoom affect scale only. Perspective views keep the original mesh.
        // Only immutable scenery with an identity transform relative to the
        // courtyard participates. Keep dynamic props and LOD groups independent.
        readonly Dictionary<(Material material,int strip),List<CombineInstance>> mapPages=new();
        readonly HashSet<Renderer> mapOriginals=new();
        readonly List<Renderer> mapBatches=new();

        void QueuePlan(MeshFilter filter,Mesh copy)
        {
            var renderer=filter.GetComponent<Renderer>();
            var key=(renderer.sharedMaterial,Mathf.FloorToInt(copy.bounds.center.z/24));
            if(!mapPages.TryGetValue(key,out var page)) mapPages[key]=page=new();
            page.Add(new CombineInstance {mesh=copy});
            mapOriginals.Add(renderer);
        }

        void FinishPlan()
        {
            foreach(var group in mapPages)
            {
                int count=0;
                foreach(var part in group.Value) count+=part.mesh.vertexCount;
                var mesh=OwnStationMesh(new Mesh {name="Map strip"});
                if(count>65535) mesh.indexFormat=IndexFormat.UInt32;
                mesh.CombineMeshes(group.Value.ToArray(),true,false);
                mesh.UploadMeshData(true);
                foreach(var part in group.Value) Object.Destroy(part.mesh);
                var host=CourtyardArt.Group(scenery,"Map strip",Vector3.zero).gameObject;
                host.AddComponent<MeshFilter>().sharedMesh=mesh;
                var r=host.AddComponent<MeshRenderer>();
                r.sharedMaterial=group.Key.material;
                r.shadowCastingMode=ShadowCastingMode.Off;
                r.enabled=false;
                mapBatches.Add(r);
            }
            mapPages.Clear();
        }
        bool mapBlocksVisible;
        void PrepareMapBlock(MeshFilter filter,Mesh source)
        {
            if(filter.name=="Wind in the leaves")
            {
                // The atlas is two-sided. Keep the exact wind weights and UVs.
                QueuePlan(filter,Object.Instantiate(source));
                return;
            }
            var v=source.vertices;
            var n=source.normals;
            var c=source.colors32;
            var uv=source.uv;
            if(n.Length!=v.Length || c.Length!=v.Length) return;
            var remap=new int[v.Length];
            var points=new List<Vector3>();
            var normals=new List<Vector3>();
            var paint=new List<Color32>();
            var tex=new List<Vector2>();
            var indices=new List<int>();
            void Keep(int i)
            {
                if(remap[i]==0)
                {
                    points.Add(v[i]);
                    normals.Add(n[i]);
                    paint.Add(c[i]);
                    if(uv.Length==v.Length) tex.Add(uv[i]);
                    remap[i]=points.Count;
                }
                indices.Add(remap[i]-1);
            }
            var direction=filter.transform.InverseTransformDirection(Quaternion.Euler(72,0,0)*Vector3.forward);
            var faces=source.triangles;
            for(int i=0;i<faces.Length;i+=3)
            {
                int a=faces[i],b=faces[i+1],d=faces[i+2];
                var normal=Vector3.Cross(v[b]-v[a],v[d]-v[a]);
                if(Vector3.Dot(direction,normal)>=0) continue;
                Keep(a); Keep(b); Keep(d);
            }
            if(points.Count==0) return;
            var map=new Mesh { name="Map surfaces" };
            if(points.Count>65535) map.indexFormat=IndexFormat.UInt32;
            map.SetVertices(points);
            map.SetNormals(normals);
            map.SetColors(paint);
            if(tex.Count>0) map.SetUVs(0,tex);
            map.SetTriangles(indices,0);
            QueuePlan(filter,map);
        }

        sealed class RenderItem
        {
            public Renderer renderer;
            public ShadowCastingMode shadows;
            public bool batched,house,actor,detail,architecture,silhouette,mapDetail;
            public float distance;
        }
        readonly List<RenderItem> sliceItems=new();
        readonly Plane[] slicePlanes=new Plane[6];
        void PrepareSliceVisibility()
        {
            FinishPlan();
            sliceItems.Clear();
            foreach(var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include,FindObjectsSortMode.None))
            {
                if(r is not (MeshRenderer or SkinnedMeshRenderer) || !r.enabled || !r.sharedMaterial ||
                   r.transform.IsChildOf(hero)) continue;
                bool actor=r is SkinnedMeshRenderer;
                bool interior=false;
                for(Transform t=r.transform;t;t=t.parent)
                    if(t.name is "Garden hall" or "Hamza's room") { interior=true; break; }
                float size=r.bounds.size.magnitude;
                bool fine=!actor && size<.48f;
                bool block=r.name.StartsWith("Block / ");
                bool remoteKit=r.name=="Block / GrowingStreet/Family";
                bool border=r.name=="Wind in the leaves";
                sliceItems.Add(new RenderItem {renderer=r,shadows=r.shadowCastingMode,actor=actor,
                    batched=mapOriginals.Contains(r),house=interior,detail=fine,architecture=block,
                    mapDetail=!actor && !block && !border && size<1.02f && r.transform!=trail,
                    silhouette=r.name.StartsWith("Branches ") || r.name=="Painted blocks",
                    distance=remoteKit?13:border?18:fine?8:actor?30:size<1.6f?14:size<4?21:90});
            }
        }

        bool sliceActive;
        void ApplySliceVisibility()
        {
            if(!gardenReady || !view) return;
            Vector3 from=view.transform.position;
            bool here=!view.orthographic && Mathf.Abs(from.x)<13 && from.z>-14 && from.z<12;
            bool overview=view.orthographic && LiveMap;
            if(overview!=mapBlocksVisible)
            {
                foreach(var batch in mapBatches) batch.enabled=overview;
                mapBlocksVisible=overview;
            }
            if(!here && !overview && !sliceActive) return;
            sliceActive=here || overview;
            foreach(var relative in residents) relative.ChooseDetail(from,sliceActive);
            foreach(var walker in walks)
                if(walker.rig!=vendorRig) walker.rig.ChooseDetail(from,sliceActive);
            vendorRig?.ChooseDetail(from,sliceActive && !gateScene);
            caretaker?.ChooseDetail(from,sliceActive);
            GeometryUtility.CalculateFrustumPlanes(view,slicePlanes);
            foreach(var item in sliceItems)
            {
                var r=item.renderer;
                if(!r) continue;
                if(overview)
                {
                    // The roof hides interior fixtures. Keep silhouettes, markers,
                    // moving actors and the route, without duplicate shadow passes.
                    if(!item.actor)
                        r.forceRenderingOff=item.batched || item.house || item.mapDetail;
                    r.shadowCastingMode=ShadowCastingMode.Off;
                    continue;
                }
                if(!here)
                {
                    if(!item.actor) r.forceRenderingOff=false;
                    r.shadowCastingMode=item.shadows;
                    continue;
                }
                if(!r.gameObject.activeInHierarchy) { if(!item.actor) r.forceRenderingOff=false; continue; }
                Bounds b=r.bounds;
                float d=b.SqrDistance(from);
                bool visible=GeometryUtility.TestPlanesAABB(slicePlanes,b);
                // The distant skyline, small decals and the flower carpet
                // receive light but need no second submission per cascade.
                bool casts=!item.detail && visible &&
                    (item.actor && d<16 || item.silhouette && d<64 ||
                     item.architecture && d<18 && b.size.sqrMagnitude<128) &&
                    (!item.architecture || SliceLighting.Active!=SliceLighting.Path.Baked);
                bool hide=d>item.distance*item.distance || item.house && d>144 || (!visible && !casts);
                if(!item.actor && r.forceRenderingOff!=hide) r.forceRenderingOff=hide;
                var mode=casts?item.shadows:ShadowCastingMode.Off;
                if(r.shadowCastingMode!=mode) r.shadowCastingMode=mode;
            }
        }
    }
}
