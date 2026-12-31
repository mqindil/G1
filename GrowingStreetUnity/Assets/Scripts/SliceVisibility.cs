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
        readonly List<(MeshFilter filter,Mesh full,Mesh plan)> mapBlocks=new();
        bool mapBlocksVisible;
        void PrepareMapBlock(MeshFilter filter,Mesh source)
        {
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
            var map=OwnStationMesh(new Mesh { name="Map surfaces" });
            if(points.Count>65535) map.indexFormat=IndexFormat.UInt32;
            map.SetVertices(points);
            map.SetNormals(normals);
            map.SetColors(paint);
            if(tex.Count>0) map.SetUVs(0,tex);
            map.SetTriangles(indices,0);
            map.UploadMeshData(true);
            mapBlocks.Add((filter,source,map));
        }

        sealed class RenderItem
        {
            public Renderer renderer;
            public ShadowCastingMode shadows;
            public bool house,actor,detail,architecture,silhouette,mapDetail;
            public float distance;
        }
        readonly List<RenderItem> sliceItems=new();
        readonly Plane[] slicePlanes=new Plane[6];
        void PrepareSliceVisibility()
        {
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
                    house=interior,detail=fine,architecture=block,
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
                foreach(var part in mapBlocks)
                    if(part.filter) part.filter.sharedMesh=overview?part.plan:part.full;
                mapBlocksVisible=overview;
            }
            if(!here && !overview && !sliceActive) return;
            sliceActive=here || overview;
            foreach(var relative in residents) relative.ChooseDetail(from,sliceActive);
            foreach(var walker in walks) walker.rig.ChooseDetail(from,sliceActive);
            vendorRig?.ChooseDetail(from,sliceActive);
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
                        r.forceRenderingOff=item.house || item.mapDetail;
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
