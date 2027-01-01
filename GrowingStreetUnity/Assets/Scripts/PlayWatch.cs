#if UNITY_EDITOR || DEVELOPMENT_BUILD || ZAR3A_CAPTURE
using System;
using System.Collections.Generic;
using UnityEngine;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        // Shared by phone tests and Linux onboarding. Report edges, not one
        // alarm per frame. These are candidates for reviewing the capture.
        sealed class PlayWatch
        {
            public int wall,occluded,penetration,stuck,fall,animation,voice;
            readonly HashSet<string> active=new(),seen=new();
            readonly Dictionary<int,Vector3> previous=new();
            readonly List<SkinnedMeshRenderer> actors=new();
            readonly List<Vector3> vertices=new();
            readonly List<int> triangles=new();
            bool[] rendered=Array.Empty<bool>();
            readonly List<Bounds> boxes=new();
            readonly Collider[] hits=new Collider[32];
            readonly RaycastHit[] rays=new RaycastHit[32];
            Mesh baked;
            float next,blockedSince=-1;
            int lastClip;
            float started;
            Vector3 lastHero;
            Action<string,Vector3> emit;
            public string Summary=>$"camera={wall} occlusion={occluded} penetration={penetration} stuck={stuck} fall={fall} pose={animation} sceneVoice={voice}";
            public void Release() { if(baked) UnityEngine.Object.Destroy(baked); }
            void Flag(string key,Vector3 p,ref int count)
            {
                if(!seen.Add(key) || active.Contains(key)) return;
                count++;
                emit(key,p);
            }
            bool Solid(Collider c)=>c && !c.isTrigger && !(c is CharacterController) &&
                !c.GetComponentInParent<SkinnedMeshRenderer>();
            void Sight(Camera cam,Vector3 target,string label)
            {
                Vector3 delta=target-cam.transform.position;
                Vector3 screen=cam.WorldToViewportPoint(target);
                if(screen.z<=0 || screen.x<0 || screen.y<0 || screen.x>1 || screen.y>1 ||
                    delta.sqrMagnitude<.25f) return;
                int n=Physics.RaycastNonAlloc(cam.transform.position,delta.normalized,rays,delta.magnitude-.22f,
                    Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
                for(int j=0;j<n;j++)
                {
                    if(!Solid(rays[j].collider)) continue;
                    Flag(label+" blocked by "+rays[j].collider.name,rays[j].point,ref occluded);
                    break;
                }
            }
            public void Poll(GardenGame g,Action<string,Vector3> output,bool proof=false)
            {
                float t=proof?Time.time:Time.realtimeSinceStartup;
                if(t<next || !g.gardenReady || !g.hero || !g.view || g.mode!=ScreenMode.Play || g.view.orthographic) return;
                next=t+(proof?.32f:.4f);
                emit=output;
                seen.Clear();
                Vector3 eye=g.view.transform.position;
                int n=Physics.OverlapSphereNonAlloc(eye,.049f,hits,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
                for(int i=0;i<n;i++) if(Solid(hits[i])) Flag("camera in "+hits[i].name,eye,ref wall);
                if(!g.first && !g.storyCamera && !g.busy)
                {
                    Sight(g.view,g.hamza.Head.position,"hero");
                    if(g.onMission && !g.story.Complete && (g.Step!=TaskId.Pickup || g.piece>=0))
                        Sight(g.view,g.Goal+Vector3.up*.4f,"objective");
                }
                Vector3 pos=g.hero.position;
                if(!g.busy && (g.move.sqrMagnitude>.24f || g.testStick.sqrMagnitude>.24f) && Flat(pos,lastHero)<.04f)
                {
                    if(blockedSince<0) blockedSince=t;
                    if(t-blockedSince>2.4f) Flag("blocked movement",pos,ref stuck);
                }
                else blockedSince=-1;
                lastHero=pos;
                int clip=g.gateScene?2:g.weeksCue?5:g.Guide==1?1:0;
                if(clip!=lastClip)
                {
                    if(lastClip!=0 && t-started<.55f) Flag("short CS-"+lastClip,pos,ref voice);
                    started=t; lastClip=clip;
                }
                if(g.dayReader && g.dayReader.isPlaying && (string.IsNullOrEmpty(g.dayCue) ||
                   g.dayReader.clip==null || string.IsNullOrEmpty(g.dayKey) || g.VoiceFor(g.dayKey)?.id!=g.dayReader.clip.name))
                    Flag("clip/caption mismatch",pos,ref voice);
                actors.Clear();boxes.Clear();
                if(!baked) { baked=new Mesh(); baked.MarkDynamic(); }
                g.GetComponentsInChildren<SkinnedMeshRenderer>(false,actors);
                for(int k=0;k<actors.Count;k++)
                {
                    var a=actors[k];
                    boxes.Add(default);
                    if(!a || !a.enabled || a.forceRenderingOff || !a.sharedMesh) continue;
                    var origin=a.transform.position;
                    if(origin.y<-.42f) Flag("floor "+a.name,origin,ref fall);
                    var bones=a.bones;
                    if(bones.Length!=15 || !bones[1] || !bones[3] || !bones[2] || !bones[5] || !bones[8] || !bones[11] || !bones[14])
                    {
                        Flag("missing pose "+a.name,origin,ref animation);
                        continue;
                    }
                    Vector3 hands=bones[5].position-bones[8].position;
                    if(Mathf.Abs(hands.y)<.06f && hands.magnitude>1.05f &&
                        Mathf.Abs(bones[5].position.y-bones[3].position.y)<.07f)
                        Flag("T pose "+a.name,origin,ref animation);
                    int id=a.GetInstanceID();
                    Vector3 feet=bones[11].position-bones[14].position;
                    var local=a.transform.InverseTransformVector(feet);
                    if(previous.TryGetValue(id,out var prior) && previous.TryGetValue(-id,out var legs) &&
                       Flat(origin,prior)>.12f && Flat(origin,prior)<.98f && (local-legs).sqrMagnitude<.000022f)
                        Flag("sliding "+a.name,origin,ref animation);
                    previous[id]=origin;previous[-id]=local;
                    // Bake one reusable mesh. Narrow phase samples actual deformed
                    // vertices inside solid colliders. Ignore sole/ground contact.
                    a.BakeMesh(baked);
                    baked.GetVertices(vertices);
                    if(vertices.Count==0) { Flag("empty rig "+a.name,origin,ref animation); continue; }
                    // BakeMesh also returns unreferenced vertices, including the cane
                    // while both hands are on the bar. Sample the live LOD's index buffer.
                    if(rendered.Length<vertices.Count) rendered=new bool[vertices.Count];
                    Array.Clear(rendered,0,vertices.Count);
                    a.sharedMesh.GetTriangles(triangles,0);
                    foreach(int index in triangles) rendered[index]=true;
                    var box=new Bounds(bones[1].position,new Vector3(.30f,.63f,.26f));
                    boxes[k]=box;
                    for(int m=0;m<k;m++)
                        if(boxes[m].size!=Vector3.zero && box.Intersects(boxes[m]))
                            Flag("body overlap "+a.name+"/"+actors[m].name,box.center,ref penetration);
                    n=Physics.OverlapCapsuleNonAlloc(origin+Vector3.up*.28f,bones[2].position,.46f,hits,
                        Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
                    for(int j=0;j<n;j++)
                    {
                        var c=hits[j];
                        if(!Solid(c) || c.transform.IsChildOf(a.transform) ||
                            c.bounds.max.y<origin.y+.13f || c is MeshCollider mc && !mc.convex) continue;
                        Bounds b=c.bounds;
                        b.Expand(-.026f);
                        int stride=c.name is "Single bed" or "Trolley"?1:17;
                        for(int v=0;v<vertices.Count;v+=stride)
                        {
                            if(!rendered[v]) continue;
                            Vector3 p=a.transform.TransformPoint(vertices[v]);
                            if(p.y<origin.y+.13f || !b.Contains(p) || (c.ClosestPoint(p)-p).sqrMagnitude>1e-8f) continue;
                            Flag("mesh "+a.name+" in "+c.name,p,ref penetration);
                            break;
                        }
                    }
                }
                active.Clear();active.UnionWith(seen);
            }
        }
    }
}
#endif
