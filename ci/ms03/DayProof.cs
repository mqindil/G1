using System;
using System.Collections;
using UnityEngine;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        void CheckDecisionResources()
        {
            var previousLeft=cards[0];
            var previousRight=cards[1];
            try
            {
                for(int id=0;id<Options.Length/2;id++)
                {
                    LoadDecisionArt(id,false);
                    var service=cards[id&1];
                    var risk=cards[1-(id&1)];
                    if(!service || !risk || service==risk || service.width!=384 || risk.width!=384 ||
                       service.height!=240 || risk.height!=240)
                        throw new InvalidOperationException("Missing or duplicate choice art "+id);
                    LoadDecisionArt(id,true);
                    if(cards[0]!=service || cards[1]!=risk)
                        throw new InvalidOperationException("Wrong comparison order "+id);
                }
                ShotEvent("PASS decision resources and comparison order");
            }
            finally { cards[0]=previousLeft; cards[1]=previousRight; }
        }

        void CheckPlantCamera()
        {
            var savedMode=mode;
            bool requested=firstRequested,wasBusy=busy,wasLobby=inLobby,wasShot=storyCamera;
            var oldEye=eye;
            var oldSubject=subject;
            float oldLens=lens;
            try
            {
                mode=ScreenMode.Play;
                inLobby=busy=storyCamera=false;
                firstRequested=false;
                ToggleCamera();
                if(!first || hamza.Skin.enabled) throw new InvalidOperationException("First-person entry");
                foreach(Action shot in new Action[]{FrameRows,WaterView})
                {
                    shot();
                    if(!storyCamera || first || !hamza.Skin.enabled || (nearHand && nearHand.gameObject.activeSelf))
                        throw new InvalidOperationException("Invisible hero or detached hand in planting shot");
                    storyCamera=false;
                    if(!first || hamza.Skin.enabled) throw new InvalidOperationException("First-person return");
                }
                ShotEvent("PASS first-person planting and watering camera return");
            }
            finally
            {
                mode=savedMode;
                inLobby=wasLobby;
                busy=wasBusy;
                firstRequested=requested;
                storyCamera=wasShot;
                eye=oldEye; subject=oldSubject; lens=oldLens;
                SyncHeroVisibility(true);
            }
        }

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

            if(!CourtyardArt.PriorHome)
            {
                CheckDecisionResources();
                CheckPlantCamera();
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
                        if(dayKey!="DrainBed" || !surplus.gameObject.activeSelf || plantedFig.sharedMesh!=wiltedTree) throw new InvalidOperationException("Overwater cue");
                        snap("Overflow");
                    }
                    else if(which==DayPanel.Water && !before && dayIndex==1 && surplus)
                    {
                        if(surplus.gameObject.activeSelf || plantedFig.sharedMesh!=youngTree)
                            throw new InvalidOperationException("Drain did not restore fig");
                        snap("Drained");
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
            if(before) WaterView();
            yield return Activity(DayPanel.Water,"WaterMeter",new[]{0,0,0,0,0,1});
            FrameRows();
            if(!before) SyncRows(true,1);
            yield return Picture("Rows");
            if(!before)
            {
                if(HintWait(1)!=6 || HintWait(2)!=6 || HintWait(3)!=12 || HintWait(4)!=12 ||
                   !float.IsPositiveInfinity(HintWait(5)) || !float.IsPositiveInfinity(HintWait(6)))
                    throw new InvalidOperationException("Hint schedule");
                Shot(Plot+new Vector3(.56f,.94f,-.91f),Plot+Vector3.up*.34f,46);
                yield return Picture("Fig");
                Shot(Plot+new Vector3(.04f,.985f,-.156f),Plot+Vector3.up*.475f,57);
                yield return Picture("FigLeaves");
                foreach(var stage in new[]{("Sown",0f),("Rocket",.20f),("Fava",.36f),("Leaflets",.69f),
                    ("Bloom",.795f),("Pods",1f)})
                {
                    SyncRows(true,stage.Item2);
                    bool leafy=stage.Item1 is "Leaflets" or "Bloom" or "Pods";
                    if(rowShoots[0].gameObject.activeSelf!=(stage.Item1=="Fava") ||
                       rowShoots[1].gameObject.activeSelf!=(stage.Item1=="Rocket") ||
                       rowLeaves[0].gameObject.activeSelf!=leafy ||
                       rowLeaves[1].gameObject.activeSelf!=(stage.Item1=="Fava" || leafy) ||
                       favaFlowers.gameObject.activeSelf!=(stage.Item1=="Bloom") ||
                       favaPods.gameObject.activeSelf!=(stage.Item1=="Pods"))
                        throw new InvalidOperationException("Wrong growth "+stage.Item1);
                    FrameRows();
                    yield return Picture(stage.Item1);
                    InspectCrop(stage.Item1=="Sown"?10:CropDay(stage.Item2));
                    yield return Picture(stage.Item1+"Close");
                }
                // CS-02 happens before the first planting, even when this test
                // follows the close-ups of the mature plants.
                story.task=TaskId.PlantKit;
                ShowTree();
                if(tree.gameObject.activeSelf || plantedRows[0].gameObject.activeSelf ||
                   plantedRows[1].gameObject.activeSelf)
                    throw new InvalidOperationException("Crops visible before planting");
                var gate=GateConversation();
                int count=0;
                while(gate.MoveNext())
                {
                    yield return frame;
                    if(++count>300) throw new InvalidOperationException("Gate timed out");
                    if(dayPanel==DayPanel.None) continue;
                    for(int j=0;j<43;j++)
                    {
                        if(!gate.MoveNext()) throw new InvalidOperationException("Gate exited");
                        yield return frame;
                    }
                    snap("Gate"+dayPanel);
                    tap(1100);
                }
                if(gateScene || doubles.Count>0) throw new InvalidOperationException("Gate cleanup");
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
