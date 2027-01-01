using UnityEngine;
using System.Collections;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        static readonly int NightId=Shader.PropertyToID("_StreetNight");
        static readonly int DuskId=Shader.PropertyToID("_StreetDusk");
        static readonly int SunId=Shader.PropertyToID("_StreetSun");
        static readonly Color LateSky=ColorOf("839BCC"), LateEquator=ColorOf("6E89AA"),
            LateGround=ColorOf("494051"), LateFog=ColorOf("35486C"), MoonLight=ColorOf("95B8FF");
        public enum MaadiTimeOfDay { Morning, Midday, Afternoon, Sunset }

        struct DayLight
        {
            public Vector4 hours;
            public Color sun,sky,equator,ground,fog;
            public Quaternion rotation;
            public float intensity,shadow,start,end,dusk,dark;
            public DayLight(string key,float x,float y,float power,string top,string middle,
                string bottom,string haze,float near,float far,float strength,float glow=0)
            {
                hours=key switch
                {
                    "FFF2D9"=>new(1,0,0,0),"FFF9EC"=>new(0,1,0,0),
                    "FFD7A3"=>new(0,0,1,0),_=>new(0,0,0,1)
                };
                sun=ColorOf(key);
                rotation=Quaternion.Euler(x,y,0);
                intensity=power;
                sky=ColorOf(top);
                equator=ColorOf(middle);
                ground=ColorOf(bottom);
                fog=ColorOf(haze);
                start=near; end=far; shadow=strength; dusk=glow; dark=0;
            }

            public static DayLight Blend(DayLight a,DayLight b,float f)=>new()
            {
                hours=Vector4.Lerp(a.hours,b.hours,f),
                sun=Color.Lerp(a.sun,b.sun,f), sky=Color.Lerp(a.sky,b.sky,f),
                rotation=Quaternion.Slerp(a.rotation,b.rotation,f),
                equator=Color.Lerp(a.equator,b.equator,f), ground=Color.Lerp(a.ground,b.ground,f),
                fog=Color.Lerp(a.fog,b.fog,f), intensity=Mathf.Lerp(a.intensity,b.intensity,f),
                shadow=Mathf.Lerp(a.shadow,b.shadow,f), start=Mathf.Lerp(a.start,b.start,f),
                end=Mathf.Lerp(a.end,b.end,f), dusk=Mathf.Lerp(a.dusk,b.dusk,f),
                dark=Mathf.Lerp(a.dark,b.dark,f)
            };
        }

        static readonly DayLight[] MaadiLights={
            new("FFF2D9",32,-42,1.05f,"C7E4F5","E3DEC9","A88F78","DCECEB",26,105,.62f),
            new("FFF9EC",62,-18,1.15f,"AED8F2","DDD9C8","9E8872","D6E7EA",30,115,.68f),
            new("FFD7A3",38,28,1f,"B8CFE8","EBCBA8","94745D","E8D4BE",24,100,.65f),
            new("FF9E5E",16,55,.85f,"E6997A","F2B688","5E464C","F0B28C",20,90,.55f,1)
        };
        static readonly Color WindowGlow=ColorOf("FFB65C");
        DayLight currentLight;
        Coroutine lightingChange;
        Material windows,lanterns;
        Texture2D weather;
        float night, sunset;
        bool timeLapse;

        void PrepareDaylight()
        {
            windows=Paint("274856");
            lanterns=Paint("FFE6AD");
            windows.EnableKeyword("_EMISSION");
            lanterns.EnableKeyword("_EMISSION");
            weather=new Texture2D(256,256,TextureFormat.RGBA32,true,true)
                {wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Trilinear};
            var data=Resources.Load<TextAsset>("Maadi/Weather");
            weather.SetPixelData(data.bytes,0);
            weather.Apply(true,true);
            Shader.SetGlobalTexture("_StreetWeather",weather);
            SetDaylight(0);
        }

        void ApplyLight(DayLight light)
        {
            currentLight=light;
            SliceLighting.SetHour(light.hours);
            night=light.dark;
            sunset=light.dusk;
            Light sun=RenderSettings.sun;
            sun.transform.rotation=light.rotation;
            sun.color=light.sun;
            sun.intensity=light.intensity;
            sun.shadowStrength=light.shadow;
            RenderSettings.ambientSkyColor=light.sky;
            RenderSettings.ambientEquatorColor=light.equator;
            RenderSettings.ambientGroundColor=light.ground;
            RenderSettings.fogColor=light.fog;
            RenderSettings.fogStartDistance=light.start;
            RenderSettings.fogEndDistance=light.end;
            Shader.SetGlobalFloat(NightId,night);
            Shader.SetGlobalFloat(DuskId,sunset);
            Shader.SetGlobalVector(SunId,-sun.transform.forward);
            windows.SetColor("_EmissionColor",WindowGlow*(sunset+.72f*night));
            lanterns.SetColor("_EmissionColor",WindowGlow*(sunset+1.18f*night));
        }

        void CancelLighting()
        {
            if(lightingChange!=null) StopCoroutine(lightingChange);
            lightingChange=null;
        }

        public void SetLightingPreset(MaadiTimeOfDay preset,float transitionSeconds=2.5f)
        {
            CancelLighting();
            var target=MaadiLights[(int)preset];
            if(transitionSeconds<=0) ApplyLight(target);
            else lightingChange=StartCoroutine(BlendLight(currentLight,target,transitionSeconds));
        }

        IEnumerator BlendLight(DayLight from,DayLight to,float seconds)
        {
            for(float elapsed=0;elapsed<seconds;elapsed+=Time.unscaledDeltaTime)
            {
                ApplyLight(DayLight.Blend(from,to,Mathf.SmoothStep(0,1,elapsed/seconds)));
                yield return null;
            }
            ApplyLight(to);
            lightingChange=null;
        }

        void SetDaylight(float t)
        {
            // Preserve story clock anchors and the night hold, including the growth insert.
            CancelLighting();
            var moon=new DayLight {hours=new(0,0,0,.55f),sun=MoonLight,rotation=Quaternion.Euler(38,-35,0),
                intensity=.56f,shadow=.34f,sky=LateSky,equator=LateEquator,ground=LateGround,
                fog=LateFog,start=20,end=92,dark=1};
            float Phase(float a,float b)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
            var lights=MaadiLights;
            ApplyLight(t<.22f?DayLight.Blend(lights[2],lights[3],Phase(.04f,.22f)):
                t<.59f?DayLight.Blend(lights[3],moon,Phase(.22f,.42f)):
                t<.81f?DayLight.Blend(moon,lights[0],Phase(.59f,.81f)):
                t<.91f?DayLight.Blend(lights[0],lights[1],Phase(.81f,.91f)):
                DayLight.Blend(lights[1],lights[2],Phase(.91f,1)));
        }

        int bloomBed;
        float insertTime,cutFade,shotSide;
        bool showGrowth;

        void SetInsert(bool show)
        {
            if(showGrowth==show) return;
            showGrowth=show;
            if(first)
            {
                held.gameObject.SetActive(!show);
                if(carrying) basket.gameObject.SetActive(!show);
            }
        }

        // Cut under a brief fade rather than flying through walls or the player.
        void FrameGrowth()
        {
            float f=insertTime;
            Vector3 center=Beds[bloomBed];
            Vector3 focus=center+Vector3.up*(.54f+.16f*f);
            Vector3 eye=center+new Vector3(.32f-.21f*f,1.34f+.12f*f,shotSide*(1.35f-.13f*f));
            view.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(focus-eye));
            view.fieldOfView=45;
        }

        float Clearance(float side)
        {
            Vector3 bed=Beds[bloomBed];
            Vector3 eye=bed+new Vector3(.2f,0,side*1.11f);
            float Space(Vector3 p)
            {
                p.y=0;
                return (p-eye).sqrMagnitude;
            }
            float score=Space(hero.position);
            foreach(var actor in neighbours) score=Mathf.Min(score,Space(actor.position));
            return score;
        }

        IEnumerator NightToMorning()
        {
            busy=timeLapse=true;
            StopMoving();
            touchButtons.Clear();
            lookFinger=-1;
            morning=0;
            const float duration=3.96f;
            bloomBed=System.Array.FindIndex(beds,b=>b is 4 or 5);
            if(chosen<beds.Length && beds[chosen] is 4 or 5) bloomBed=chosen;
            bool advanced=false;
            float start=Time.time;
            for(;;)
            {
                float f=Mathf.Clamp01((Time.time-start)/duration);
                SetDaylight(Mathf.Clamp01(f/.81f));
                cutFade=Mathf.Max(1-Mathf.Abs(f-.545f)/.049f,1-Mathf.Abs(f-.947f)/.046f);
                insertTime=Mathf.InverseLerp(.545f,.947f,f);
                SetInsert(f>=.545f && f<.947f);
                if(!advanced && f>=.45f)
                {
                    advanced=true;
                    shotSide=Clearance(1)>Clearance(-1)?1:-1;
                    GrowOvernight();
                }
                if(advanced)
                    for(int i=0;i<shoots.Length;i++)
                        if(growing[i] && shoots[i]!=null)
                        {
                            float open=Mathf.InverseLerp(.586f+.014f*i,.854f+.014f*i,f);
                            shoots[i].Grow(open);
                        }
                if(f>=1) break;
                yield return null;
            }
            SetDaylight(0);
            // Neither player pays a time penalty for the mandatory transition.
            if(duel) timerStart+=Mathf.FloorToInt(Time.time)-Mathf.FloorToInt(start);
            Celebrate();
            timeLapse=busy=false;
            visibleHint=null;
        }

        void GrowOvernight()
        {
            for(int i=0;i<beds.Length;i++)
            {
                growing[i]=beds[i] is 4 or 5;
                if(growing[i]) beds[i]++;
            }
            day++;
            if(!duel && story.ReadyForNextLevel)
                project.BedAction(("next_day","Next day"),false);
            message=System.Array.Exists(beds, stage=>stage==6)?"harvest_hint":"wait";
            RefreshBeds();
            Save();
        }

        void OnDestroy()
        {
            if(owner!=this) return;
#if DEVELOPMENT_BUILD && (UNITY_ANDROID || ZAR3A_CAPTURE) && !UNITY_EDITOR
            EndProbe();
            ShutdownTools();
#endif
            ReleaseMenu();
            if(dustPigment) Destroy(dustPigment);
            owner=null;
            if(profileTile) { Destroy(profileTile.texture); Destroy(profileTile); }
            if(balooLatin) Destroy(balooLatin);
            if(balooArabic) Destroy(balooArabic);
            if(readex) Destroy(readex);
            if(profileKufi) Destroy(profileKufi);
            if(pathMesh) Destroy(pathMesh);
            if(trailInk) Destroy(trailInk);
            if(floodSurface) Destroy(floodSurface);
            if(sunsetLoam) Destroy(sunsetLoam);
            if(repairMesh) Destroy(repairMesh);
            if(caseMesh) Destroy(caseMesh);
            houseCues?.Release();
            foreach(var mesh in stationMeshes) if(mesh) Destroy(mesh);
            stationMeshes.Clear();
            foreach(var card in cards) if(card) { card.Release(); Destroy(card); }
            if(weather) Destroy(weather);
            Shader.SetGlobalFloat(NightId,0);
            Shader.SetGlobalFloat(DuskId,0);
        }
    }
}
