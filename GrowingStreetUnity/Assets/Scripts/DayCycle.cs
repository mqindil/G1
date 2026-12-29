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
        static readonly Color LateSky=ColorOf("435575"), LateEquator=ColorOf("374561"),
            LateGround=ColorOf("292838"), LateFog=ColorOf("35486C"),
            Amber=ColorOf("FFAE74"), Twilight=ColorOf("FFBB92"), MoonLight=ColorOf("95B8FF");
        Color daySky,dayEquator,dayGround,dayFog,daySun;
        Material windows,lanterns;
        Texture2D weather;
        float night, sunset;
        bool timeLapse;

        void PrepareDaylight()
        {
            daySky=RenderSettings.ambientSkyColor;
            dayEquator=RenderSettings.ambientEquatorColor;
            dayGround=RenderSettings.ambientGroundColor;
            dayFog=RenderSettings.fogColor;
            daySun=RenderSettings.sun.color;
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

        void SetDaylight(float t)
        {
            // The clock starts in the afternoon, crosses midnight at .5,
            // then returns through morning. Both ends use identical light.
            float phase=Mathf.Clamp01(t);
            float evening=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.04f,.22f,phase));
            float dawn=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.59f,.81f,phase));
            float morningLight=dawn*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.81f,1,phase)));
            night=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.22f,.42f,phase))*(1-dawn);
            sunset=evening*(1-night)*(1-dawn);
            Light sun=RenderSettings.sun;
            float altitude=44-28*sunset-12*morningLight-6*night;
            sun.transform.rotation=Quaternion.Euler(altitude,-35+36*sunset-42*morningLight,0);
            sun.color=Color.Lerp(Color.Lerp(daySun,Amber,sunset),MoonLight,night);
            sun.intensity=Mathf.Lerp(DayIntensity-.27f*sunset-.10f*morningLight,.27f,night);
            sun.shadowStrength=.68f-.20f*night;
            RenderSettings.ambientSkyColor=Color.Lerp(Color.Lerp(daySky,Twilight,sunset*.65f),LateSky,night);
            RenderSettings.ambientEquatorColor=Color.Lerp(dayEquator,LateEquator,night);
            RenderSettings.ambientGroundColor=Color.Lerp(dayGround,LateGround,night);
            RenderSettings.fogColor=Color.Lerp(Color.Lerp(dayFog,Twilight,sunset),LateFog,night);
            Shader.SetGlobalFloat(NightId,night);
            Shader.SetGlobalFloat(DuskId,sunset);
            Shader.SetGlobalVector(SunId,-sun.transform.forward);
            float lit=Mathf.SmoothStep(0,1,night+.22f*sunset);
            windows.SetColor("_EmissionColor",new Color(.95f,.55f,.19f)*(.72f*lit));
            lanterns.SetColor("_EmissionColor",new Color(1,.71f,.32f)*(1.18f*lit));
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
            owner=null;
            if(profileTile) { Destroy(profileTile.texture); Destroy(profileTile); }
            if(balooLatin) Destroy(balooLatin);
            if(balooArabic) Destroy(balooArabic);
            if(readex) Destroy(readex);
            if(profileKufi) Destroy(profileKufi);
            if(pathMesh) Destroy(pathMesh);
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
