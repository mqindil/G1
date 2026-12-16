#if UNITY_EDITOR
using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        public bool PlasticPreviewReady { get; private set; }
        public bool PlasticPreviewFailed { get; private set; }
        public Camera PlasticPreviewCamera=>PlasticPreviewReady?view:null;
        PlayableDirector plasticDirector;
        CinemachineBrain plasticBrain;
        CinemachineCamera[] plasticCameras;
        Transform previewBottle,previewRipple,previewFish,previewTail;
        int plasticStart=-1;
        float previewStartTime;
        bool previewRecording;
        float normalFogStart,normalFogEnd;
        Color normalFog,normalAmbient,normalSky;
        float normalLight;
        CameraClearFlags normalClear;

        void BeginPlasticPreview()
        {
            StartStory(); // PrepareInspection chose a temporary in-memory save.
            busy=true;
            first=false;
            body.enabled=false;
            Equip(Tool.Hand);
            hero.SetPositionAndRotation(RiverView,Quaternion.Euler(0,-90,0));
            hamza.ResetPose();
            hamza.Skin.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.On;
            hamza.GroundShade();
            if(trail) trail.gameObject.SetActive(false);
            if(destination) destination.gameObject.SetActive(false);
            if(nearHand) nearHand.gameObject.SetActive(false);
            if(parcel) parcel.gameObject.SetActive(false);
            if(riverToken) riverToken.gameObject.SetActive(false);

            var stage=Group(transform,"Plastic preview only",Vector3.zero);
            previewBottle=Scrap(stage,1);
            var school=RiverLife(stage);
            previewFish=school[0].body;
            previewTail=school[0].tail;
            for(int i=1;i<school.Length;i++) school[i].body.gameObject.SetActive(false);
            previewRipple=Group(stage,"Contact ripple",Vector3.zero);
            // Same geometry and material as the real river consequence.
            for(int i=0;i<16;i++)
            {
                float a=i*22.5f;
                Box(previewRipple,"Ripple arc",.35f*Mathf.Sin(a*Mathf.Deg2Rad),0,
                    .35f*Mathf.Cos(a*Mathf.Deg2Rad),.141f,.009f,.019f,"C2E9DC")
                    .localRotation=Quaternion.Euler(0,a,0);
            }
            normalFogStart=RenderSettings.fogStartDistance;
            normalFogEnd=RenderSettings.fogEndDistance;
            normalFog=RenderSettings.fogColor;
            normalAmbient=RenderSettings.ambientEquatorColor;
            normalSky=RenderSettings.ambientSkyColor;
            normalLight=RenderSettings.sun.intensity;
            normalClear=view.clearFlags;
            view.tag="MainCamera";
            view.aspect=1280f/720;
            plasticBrain=view.gameObject.AddComponent<CinemachineBrain>();
            plasticBrain.UpdateMethod=CinemachineBrain.UpdateMethods.ManualUpdate;
            plasticBrain.DefaultBlend=new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.Cut,0);
            plasticDirector=stage.gameObject.AddComponent<PlayableDirector>();
            plasticDirector.playOnAwake=false;
            plasticDirector.timeUpdateMode=DirectorUpdateMode.Manual;
            var timeline=ScriptableObject.CreateInstance<TimelineAsset>();
            timeline.name="Plastic in the Nile - review only";
            timeline.durationMode=TimelineAsset.DurationMode.FixedLength;
            timeline.fixedDuration=PlasticFilmTiming.Frames/(double)PlasticFilmTiming.Fps;
            var track=timeline.CreateTrack<CinemachineTrack>(null,"Three camera cuts");
            plasticDirector.playableAsset=timeline;
            plasticDirector.SetGenericBinding(track,plasticBrain);
            plasticCameras=new CinemachineCamera[3];
            string[] names={"01 - Nile and Hamza","02 - Bottle and ripple","03 - Fish turns away"};
            int[] boundaries={0,PlasticFilmTiming.EntryFrame,PlasticFilmTiming.UnderwaterFrame,PlasticFilmTiming.Frames};
            for(int i=0;i<names.Length;i++)
            {
                var cam=Group(stage,names[i],Vector3.zero).gameObject.AddComponent<CinemachineCamera>();
                cam.Lens.FieldOfView=i==0?45:i==1?39:42;
                cam.Lens.NearClipPlane=.035f;
                cam.Lens.FarClipPlane=i==2?8:125;
                plasticCameras[i]=cam;
                var clip=track.CreateClip<CinemachineShot>();
                clip.displayName=names[i];
                clip.start=boundaries[i]/(double)PlasticFilmTiming.Fps;
                clip.duration=(boundaries[i+1]-boundaries[i])/(double)PlasticFilmTiming.Fps;
                var shot=(CinemachineShot)clip.asset;
                shot.VirtualCamera=new ExposedReference<CinemachineVirtualCameraBase>{exposedName=new PropertyName("PlasticShot"+i)};
                plasticDirector.SetReferenceValue(shot.VirtualCamera.exposedName,cam);
            }
            plasticDirector.RebuildGraph();
            PlasticPreviewReady=true;
            try { SamplePlasticPreview(0); }
            catch { PlasticPreviewFailed=true; throw; }
        }

        public void ArmPlasticPreview(bool forRecording=false)
        {
            if(!PlasticPreviewReady || PlasticPreviewFailed)
                throw new InvalidOperationException("Open a working plastic preview first.");
            SamplePlasticPreview(0);
            previewRecording=forRecording;
            previewStartTime=Time.realtimeSinceStartup;
            plasticStart=Time.frameCount+1;
        }

        public void HoldPlasticPreview()
        {
            plasticStart=-1;
        }

        void TickPlasticPreview()
        {
            if(plasticStart<0) return;
            int frame=previewRecording?Math.Max(0,Time.frameCount-plasticStart):
                Mathf.FloorToInt((Time.realtimeSinceStartup-previewStartTime)*PlasticFilmTiming.Fps);
            try { SamplePlasticPreview(Math.Min(frame,PlasticFilmTiming.Frames-1)); }
            catch(Exception ex)
            {
                PlasticPreviewFailed=true;
                HoldPlasticPreview();
                Debug.LogException(ex);
            }
            if(frame>=PlasticFilmTiming.Frames-1) plasticStart=-1;
        }

        public void SamplePlasticPreview(int frame)
        {
            if(!PlasticPreviewReady) return;
            float t=PlasticFilmTiming.Seconds(frame);
            int shot=PlasticFilmTiming.Shot(frame);
            float turn=PlasticFilmTiming.Ease(t,5.6f,8.3f);
            var bottle=PlasticFilmTiming.Bottle(t);
            var fish=PlasticFilmTiming.Fish(t);
            previewBottle.gameObject.SetActive(shot!=0);
            previewBottle.SetPositionAndRotation(new Vector3(bottle.x,bottle.y,bottle.z),
                Quaternion.Euler(0,8+6*Mathf.Sin(t*.9f),bottle.roll));
            previewFish.SetPositionAndRotation(new Vector3(fish.x,fish.y,fish.z),
                Quaternion.Euler(0,fish.yaw,2*Mathf.Sin(t*4)));
            previewTail.localRotation=Quaternion.Euler(0,(15+13*turn)*Mathf.Sin(t*18),0);
            float spread=PlasticFilmTiming.Ease(t,4,5.5f);
            previewRipple.gameObject.SetActive(t>=4 && t<5.5f);
            previewRipple.position=new Vector3(bottle.x,PlasticFilmTiming.Surface+.016f,bottle.z);
            previewRipple.localScale=Vector3.one*Mathf.Lerp(.23f,1.12f,spread);

            // Hamza observes from the legal walkway. No disposal action is taught.
            hamza.Idle(t,0);
            hamza.Head.localRotation=Quaternion.Euler(2+10*PlasticFilmTiming.Ease(t,1.3f,2.5f),-7,0);
            bool below=shot==2;
            RenderSettings.fogStartDistance=below?.45f:normalFogStart;
            RenderSettings.fogEndDistance=below?7:normalFogEnd;
            RenderSettings.fogColor=below?ColorOf("397D80"):normalFog;
            RenderSettings.ambientEquatorColor=below?ColorOf("83B7BA"):normalAmbient;
            RenderSettings.ambientSkyColor=below?ColorOf("A8D0CD"):normalSky;
            RenderSettings.sun.intensity=below?normalLight*.72f:normalLight;
            view.clearFlags=below?CameraClearFlags.SolidColor:normalClear;
            view.backgroundColor=below?RenderSettings.fogColor:ColorOfSky;

            // Timeline selects the camera. The same time drives every actor,
            // including the fish that continues swimming across both cuts.
            for(int i=0;i<3;i++)
            {
                var c=PlasticFilmTiming.Camera(i,t);
                PosePlasticCamera(i,new Vector3(c.x,c.y,c.z),new Vector3(c.ax,c.ay,c.az));
            }
            plasticDirector.time=t;
            plasticDirector.Evaluate();
            plasticBrain.ManualUpdate();
            // Reject a broken Timeline binding or accidental camera blend.
            var expected=plasticCameras[shot];
            if(Vector3.Distance(view.transform.position,expected.transform.position)>.025f ||
                Quaternion.Angle(view.transform.rotation,expected.transform.rotation)>1)
            {
                PlasticPreviewFailed=true;
                throw new InvalidOperationException("Plastic preview camera binding failed at frame "+frame);
            }
        }

        void PosePlasticCamera(int i,Vector3 eye,Vector3 aim)
        {
            plasticCameras[i].transform.SetPositionAndRotation(eye,Quaternion.LookRotation(aim-eye));
        }
    }
}
#endif
