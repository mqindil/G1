using System.Collections.Generic;
using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        readonly List<Transform> familyHeads = new();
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
            heroHead.localRotation=Quaternion.Euler(busy?12:nod,first?0:Mathf.Clamp(Mathf.DeltaAngle(hero.eulerAngles.y,yaw)*.29f,-31,31),0);
            for(int i=0;i<familyHeads.Count;i++)
            {
                var face=familyHeads[i];
                Vector3 toward=neighbours[i].InverseTransformPoint(hero.position+Vector3.up*1.58f)-face.localPosition;
                float turn=toward.sqrMagnitude<15?Mathf.Clamp(Mathf.Atan2(toward.x,toward.z)*Mathf.Rad2Deg,-34,34):Mathf.Sin(i+now*.65f)*9;
                float talk=helper==i && Time.unscaledTime<hintUntil?Mathf.Sin(now*6)*3:0;
                face.localRotation=Quaternion.Slerp(face.localRotation,Quaternion.Euler(2+nod+talk,turn,0),Time.deltaTime*5);
            }
            if(morning>0)
            {
                morning=Mathf.MoveTowards(morning,0,Time.deltaTime*.82f);
                RenderSettings.sun.intensity=1.23f+.36f*Mathf.Sin(morning*Mathf.PI);
            }
            view.backgroundColor=ColorOfSky;
        }

        static readonly Color ColorOfSky = ColorOf("B6DCEB");
    }
}
