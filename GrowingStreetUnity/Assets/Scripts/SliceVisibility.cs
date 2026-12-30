using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        sealed class RenderItem
        {
            public Renderer renderer;
            public ShadowCastingMode shadows;
            public bool house,actor,detail,architecture;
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
                sliceItems.Add(new RenderItem {renderer=r,shadows=r.shadowCastingMode,actor=actor,
                    house=interior,detail=fine,architecture=block,
                    distance=fine?11:actor?30:size<1.6f?21:size<4?32:90});
            }
        }

        bool sliceActive;
        void ApplySliceVisibility()
        {
            if(!gardenReady || !view) return;
            Vector3 from=view.transform.position;
            bool here=!view.orthographic && Mathf.Abs(from.x)<13 && from.z>-14 && from.z<12;
            if(!here && !sliceActive) return;
            sliceActive=here;
            GeometryUtility.CalculateFrustumPlanes(view,slicePlanes);
            foreach(var item in sliceItems)
            {
                var r=item.renderer;
                if(!r) continue;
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
                bool casts=!item.detail && d<144 && (visible || d<16) &&
                    (!item.architecture || SliceLighting.Active!=SliceLighting.Path.Baked);
                bool hide=d>item.distance*item.distance || item.house && d>144 || (!visible && !casts);
                if(!item.actor && r.forceRenderingOff!=hide) r.forceRenderingOff=hide;
                var mode=casts?item.shadows:ShadowCastingMode.Off;
                if(r.shadowCastingMode!=mode) r.shadowCastingMode=mode;
            }
        }
    }
}
