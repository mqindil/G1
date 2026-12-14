using System;

namespace GrowingStreet
{
    // References to in-engine choreography, never serialized into the save.
    enum Clip
    {
        Gloves, Lift, Sort, Clear, StandBack, Supervise, Sealed,
        Dig, Set, Cover, Fill, Pour, Moist, Reuse, Recycle, Dispose, Separate
    }

    readonly struct LessonStep
    {
        public readonly Clip motion;
        public readonly string label;
        public readonly float duration, fieldOfView;
        public LessonStep(Clip motion,string label,float duration,float fieldOfView=43)
        {
            this.motion=motion;
            this.label=label;
            this.duration=duration;
            this.fieldOfView=fieldOfView;
        }
    }

    // The final shot is the expected result. This cursor cannot advance a Restoration.
    sealed class LessonSequence
    {
        public readonly TaskId objective;
        readonly LessonStep[] shots;
        public int Index { get; private set; }
        public float Phase { get; private set; }
        public int Count=>shots.Length;
        public LessonStep Current=>shots[Index];
        public bool Result=>Index==Count-1;
        public bool Finished { get; private set; }

        public LessonSequence(TaskId task)
        {
            objective=task;
            shots=task switch
            {
                TaskId.Garden=>new LessonStep[]{
                    new(Clip.Gloves,"Gloves on",2.6f),
                    new(Clip.Lift,"Pick up",3.2f,49),
                    new(Clip.Sort,"Sort",3.1f,47),
                    new(Clip.Clear,"Clean ground",1.6f,49)},
                TaskId.Pool=>new LessonStep[]{
                    new(Clip.StandBack,"Stay back",2.3f,51),
                    new(Clip.Supervise,"Pump with an adult",3.8f,53),
                    new(Clip.Sealed,"Sealed tank",1.7f)},
                TaskId.PlantKit=>new LessonStep[]{
                    new(Clip.Dig,"Dig",2.9f),
                    new(Clip.Set,"Plant the fig",3.1f),
                    new(Clip.Cover,"Cover roots",2.8f),
                    new(Clip.Fill,"Fill at clean tap",3.1f,47),
                    new(Clip.Pour,"Water, then stop",3.6f,46),
                    new(Clip.Moist,"Moist soil",1.9f)},
                TaskId.Collection=>new LessonStep[]{
                    new(Clip.Reuse,"Reuse",3),
                    new(Clip.Recycle,"Recycle",3),
                    new(Clip.Dispose,"Dispose safely",2.6f),
                    new(Clip.Separate,"Keep separate",1.7f)},
                _=>throw new ArgumentOutOfRangeException(nameof(task))
            };
        }

        public void Tick(float seconds)
        {
            if(!Finished && seconds>0) Phase=Math.Min(1,Phase+seconds/Current.duration);
        }
        public void Previous()
        {
            if(Finished || Index==0) return;
            Index--;
            Replay();
        }
        public void Replay() { if(!Finished) Phase=0; }
        public void Next()
        {
            if(Finished || Phase<1) return;
            if(Result) Finished=true;
            else { Index++; Replay(); }
        }
        public bool Ready(TaskId current)=>current==objective && Finished;
    }
}
