using System;
using System.Collections;
using UnityEngine;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        IEnumerator DayProof(Action<string> snap,Action<int> tap)
        {
            var frame=new WaitForEndOfFrame();
            // Exercise the same state transition methods used by live saves.
            foreach(bool modern in new[]{false,true})
            {
                var save=new Restoration {task=TaskId.Pickup,drainLesson=modern};
                for(int i=0;i<(modern?5:6);i++)
                {
                    if(!save.Advance(TaskId.Pickup,i) || !save.Valid() || save.Advance(TaskId.Sort,(i+1)%3) ||
                       !save.Advance(TaskId.Sort,i%3) || !save.Valid()) throw new InvalidOperationException("Sort checkpoint");
                    save=JsonUtility.FromJson<Restoration>(JsonUtility.ToJson(save));
                }
                if(save.task!=TaskId.Pool || save.Available(5) || !save.Advance(TaskId.Pool) ||
                   !save.Advance(TaskId.Pump,0) || !save.Advance(TaskId.Pump,2) || save.GreenKey ||
                   !save.Advance(TaskId.Pump,3) || !save.Valid() || save.GreenKey!=modern)
                    throw new InvalidOperationException("Gedo checkpoint");
            }

            var original=story;
            bool before=CourtyardArt.PriorHome;
            story=new Restoration {drainLesson=!before,sorted=before?63:31,task=TaskId.Pool};
            SetInspectionPose(Observer+Vector3.up*.035f,-90);
            SyncYard();
            ShowTree();
            Shot(Pool+new Vector3(1.36f,1.54f,-1.14f),Pool+Vector3.up*.05f,49);
            IEnumerator Picture(string label)
            {
                for(int i=0;i<5;i++) yield return frame;
                CheckLens(label);
                snap(label);
            }
            IEnumerator Press(int input)
            {
                if(!before) tap(1100+input);
                for(int i=0;i<3;i++) yield return frame;
            }
            IEnumerator Activity(DayPanel which,string shot,int[] inputs)
            {
                var sequence=DayPrompt(which);
                if(!before && !sequence.MoveNext()) throw new InvalidOperationException("No day activity");
                yield return Picture(shot);
                foreach(int action in inputs)
                {
                    yield return Press(action);
                    if(which==DayPanel.Water && !before && dayIndex==3)
                    {
                        if(dayKey!="DrainBed") throw new InvalidOperationException("Overwater cue");
                        snap("Overflow");
                    }
                }
                if(!before && sequence.MoveNext()) throw new InvalidOperationException("Unfinished "+shot);
            }

            arabic=true;
            yield return Activity(DayPanel.Drain,"Drain",new[]{0,1});
            story.task=TaskId.PlantKit;
            SyncYard();
            FrameRows();
            yield return Activity(DayPanel.Order,"Order",new[]{2,0,1,2,3});
            story.task=TaskId.Fill;
            ShowTree();
            SyncRows(false,0);
            arabic=false;
            yield return Activity(DayPanel.Seeds,"Sow",new[]{0,1});
            story.task=TaskId.Irrigate;
            arabic=true;
            yield return Activity(DayPanel.Water,"WaterMeter",new[]{0,0,0,0,0,1});
            FrameRows();
            if(!before) SyncRows(true,1);
            yield return Picture("Rows");
            if(!before)
            {
                if(HintWait(1)!=6 || HintWait(2)!=6 || HintWait(3)!=12 || HintWait(4)!=12 ||
                   !float.IsPositiveInfinity(HintWait(5)) || !float.IsPositiveInfinity(HintWait(6)))
                    throw new InvalidOperationException("Hint schedule");
                foreach(var stage in new[]{("Sown",0f),("Rocket",.20f),("Fava",.36f),("Leaflets",.69f)})
                {
                    SyncRows(true,stage.Item2);
                    if(rowShoots[0].gameObject.activeSelf!=(stage.Item1=="Fava") ||
                       rowShoots[1].gameObject.activeSelf!=(stage.Item1=="Rocket") ||
                       rowLeaves[0].gameObject.activeSelf!=(stage.Item1=="Leaflets") ||
                       rowLeaves[1].gameObject.activeSelf!=(stage.Item1 is "Fava" or "Leaflets") ||
                       favaPods.gameObject.activeSelf) throw new InvalidOperationException("Wrong growth "+stage.Item1);
                    yield return Picture(stage.Item1);
                }
                SyncRows(true,1);
            }
            if(!before)
            {
                // Read markers only in this temporary Linux process. Exercise the
                // same selection branch a future recorded, enabled line will use.
                var line=VoiceFor("MakeHole");
                foreach(bool rtl in new[]{false,true})
                {
                    arabic=rtl;
                    line.en=!rtl;
                    line.ar=rtl;
                    SyncDayVoice(null);
                    SyncDayVoice("MakeHole");
                    ReplayDayVoice();
                    SyncDayVoice("MakeHole");
                    if(!dayReader || !dayReader.clip || dayReader.clip.name!=line.id ||
                       dayReader.clip.channels!=1 || dayReader.clip.frequency!=24000 ||
                       dayReader.clip!=Resources.Load<AudioClip>("Voice/"+(rtl?"ar/":"en/")+line.id))
                        throw new InvalidOperationException("Wrong mobile clip");
                    SyncDayVoice(null);
                    if(dayReader.clip) throw new InvalidOperationException("Stale clip");
                }
                ShotEvent("proof 5/6 pickup saves, drain retry, planting order, seeds, moisture overflow and both locale clips");
            }
            storyCamera=false;
            story=original;
        }
    }
}
