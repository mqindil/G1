using System;
using System.Collections;
using UnityEngine;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        bool exhibition;
        Vector3 photo_eye,photo_focus;
        float photo_lens;
        void SliceLens()
        {
            if(!exhibition) return;
            view.transform.SetPositionAndRotation(photo_eye,Quaternion.LookRotation(photo_focus-photo_eye));
            view.fieldOfView=photo_lens;
            Shader.SetGlobalVector(SightLine,Vector4.zero);
            foreach(var c in GetComponentsInChildren<Canvas>()) c.enabled=false;
        }

        IEnumerator SliceProof(Action<string> snap)
        {
            exhibition=true;
            var frame=new WaitForEndOfFrame();
            foreach(int grade in new[]{1,3,5})
            {
                confirmedGrade=grade;
                FitPupil();
                photo_focus=hero.position+Vector3.up*PupilHeight*.51f;
                photo_eye=photo_focus+(hero.forward+.18f*hero.right)*2.85f+Vector3.up*.12f;
                photo_lens=33;
                for(int j=0;j<5;j++) yield return frame;
                snap("Pupil"+grade);
                photo_focus=hero.position+Vector3.up*(PupilHeight-.197f);
                photo_eye=photo_focus+hero.forward*.84f+hero.right*.19f;
                photo_lens=34;
                yield return frame;
                yield return frame;
                snap("Portrait"+grade);
            }
        }
    }
}
