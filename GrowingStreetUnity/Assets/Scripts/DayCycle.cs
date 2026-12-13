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
        static readonly Color LateSky=ColorOf("344166"), LateEquator=ColorOf("263557"),
            LateGround=ColorOf("191D31"), LateFog=ColorOf("35486C"),
            Amber=ColorOf("FF9952"), Twilight=ColorOf("FFBB92"), MoonLight=ColorOf("95B8FF");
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
            float arc=Mathf.Clamp01(Mathf.Sin(t*Mathf.PI));
            night=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.55f,.93f,arc));
            sunset=Mathf.Sin(Mathf.PI*Mathf.InverseLerp(0,.96f,arc));
            Light sun=RenderSettings.sun;
            sun.transform.rotation=Quaternion.Euler(44-32*sunset,-35+Mathf.Sin(t*2*Mathf.PI)*48,0);
            sun.color=Color.Lerp(Color.Lerp(daySun,Amber,sunset),MoonLight,night);
            sun.intensity=Mathf.Lerp(1.06f-.4f*sunset,.18f,night);
            RenderSettings.ambientSkyColor=Color.Lerp(Color.Lerp(daySky,Twilight,sunset*.65f),LateSky,night);
            RenderSettings.ambientEquatorColor=Color.Lerp(dayEquator,LateEquator,night);
            RenderSettings.ambientGroundColor=Color.Lerp(dayGround,LateGround,night);
            RenderSettings.fogColor=Color.Lerp(Color.Lerp(dayFog,Twilight,sunset),LateFog,night);
            Shader.SetGlobalFloat(NightId,night);
            Shader.SetGlobalFloat(DuskId,sunset);
            Shader.SetGlobalVector(SunId,-sun.transform.forward);
            windows.SetColor("_EmissionColor",new Color(.95f,.55f,.19f)*(.6f*night));
            lanterns.SetColor("_EmissionColor",new Color(1,.71f,.32f)*night);
        }

        IEnumerator NightToMorning()
        {
            busy=timeLapse=true;
            StopMoving();
            touchButtons.Clear();
            lookFinger=-1;
            morning=0;
            const float duration=2.85f;
            bool advanced=false;
            float start=Time.time;
            for(;;)
            {
                float f=Mathf.Clamp01((Time.time-start)/duration);
                SetDaylight(f);
                if(!advanced && f>=.51f)
                {
                    advanced=true;
                    GrowOvernight();
                }
                if(advanced)
                    for(int i=0;i<shoots.Length;i++)
                        if(shoots[i] && growthBase[i]>0)
                        {
                            float open=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.61f,.99f,f));
                            shoots[i].localScale=Vector3.one*Mathf.Lerp(growthBase[i],1,open);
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
                growthBase[i]=beds[i]==4?.035f:beds[i]==5?.48f:0;
                if(beds[i] is 4 or 5) beds[i]++;
            }
            day++;
            message=System.Array.Exists(beds, stage=>stage==6)?"harvest_hint":"wait";
            RefreshBeds();
            Save();
        }

        void OnDestroy()
        {
            if(weather) Destroy(weather);
            Shader.SetGlobalFloat(NightId,0);
            Shader.SetGlobalFloat(DuskId,0);
        }
    }
}
