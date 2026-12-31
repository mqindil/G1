using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        Transform heroHead;
        AudioClip chime;
        AudioSource breeze;
        float morning;

        void BuildAmbience()
        {
            var sky=Resources.Load<Shader>("Maadi/Sky");
            if(sky && sky.isSupported)
            {
                RenderSettings.skybox=new Material(sky);
                view.clearFlags=CameraClearFlags.Skybox;
            }
            PrepareDaylight();
            chime=Resources.Load<AudioClip>("Maadi/Bloom");
            breeze=gameObject.AddComponent<AudioSource>();
            breeze.playOnAwake=false;
            breeze.loop=true;
            breeze.volume=.23f;
            breeze.clip=Resources.Load<AudioClip>("Maadi/LeavesRustle");
            if(breeze.clip) breeze.Play();
        }

        void Celebrate()
        {
            if(chime) gardenAudio.PlayOneShot(chime,.47f);
            morning=1;
        }

        void UpdateWorldMood()
        {
            float now=Time.time;
            float nod=1.4f*Mathf.Sin(now*1.45f);
            if (!inLobby)
            {
                float glance=first?0:Mathf.Clamp(Mathf.DeltaAngle(hero.eulerAngles.y,yaw)*.18f+turnRate*.044f,-29,29);
                heroHead.localRotation=Quaternion.Slerp(heroHead.localRotation,
                    Quaternion.Euler(busy?9:nod-3*walkSpeed,busy?0:glance+2.8f*hamza.Sway,busy?0:-1.1f*hamza.Sway),1-Mathf.Exp(-Time.deltaTime*9));
            }
            WalkResidents(now);
            AnimateLeak(now);
            if(!busy || timeLapse)
                for(int i=0;i<shoots.Length;i++) shoots[i]?.Breeze(now);
            if(mode==ScreenMode.Play || mode==ScreenMode.Home || mode==ScreenMode.Map) Drive(Time.deltaTime);
            if(morning>0)
            {
                morning=Mathf.MoveTowards(morning,0,Time.deltaTime*.82f);
                RenderSettings.sun.intensity=currentLight.intensity+.12f*Mathf.Sin(morning*Mathf.PI);
            }
            view.backgroundColor=Color.Lerp(ColorOfSky,LateSky,night);
        }

        static readonly Color ColorOfSky = ColorOf("B6DCEB");
    }
}
