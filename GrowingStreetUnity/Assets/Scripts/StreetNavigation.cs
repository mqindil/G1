using System;
using System.Collections;
using System.Collections.Generic;

namespace GrowingStreet
{
    // Ephemeral projection of confirmed actions. Never serialised or used for progression.
    sealed class MissionLedger
    {
        public enum Source { Guide, Goal, Button, Water, Destination, Text }
        public readonly struct Row
        {
            public readonly Source Kind;
            public readonly int Id, Piece;
            public readonly string Number, Count, Caption, Key;
            public Row(int number,Source kind,int id,int count,int piece,string caption,string key=null)
            {
                Number=number.ToString(); Kind=kind; Id=id; Piece=piece;
                Count=count>0?"×"+count:null; Caption=caption; Key=key;
            }
        }

        readonly List<Row> lines=new(40);
        public IReadOnlyList<Row> Lines=>lines;
        int deposited, handoffs, phase, guide;
        bool started, firstClosed, finalClosed;
        public int Showing { get; private set; }

        void Add(Source source,int index,int count=0,int piece=-1,string caption=null)
            =>lines.Add(new Row(lines.Count+1,source,index,count,piece,caption));

        // Read the real checkpoint after the action, including during animations.
        // An older save contains a mask but no historical pickup order.
        public void Observe(Restoration state)
        {
            if(Showing!=0 || state==null || !state.Valid()) return;
            if(!started)
            {
                started=true;
                firstClosed=state.Restored;
                finalClosed=state.ReadyForNextLevel;
                if(firstClosed) phase=(int)TaskId.Collection;
                else if(state.Deposits>0) deposited=state.sorted;
            }
            if(!firstClosed)
            {
                while(guide<state.guide)
                {
                    if(guide==1 || guide==2 || guide==7) Add(Source.Guide,guide);
                    guide++;
                }
                while(phase<(int)state.task && phase<(int)TaskId.Collection)
                {
                    var step=(TaskId)phase;
                    if(step==TaskId.Pickup || step==TaskId.Sort)
                    {
                        if(phase==(int)TaskId.Pickup && deposited!=0)
                        {
                            int total=0;
                            for(int bits=deposited;bits!=0;bits>>=1) total+=bits&1;
                            Add(Source.Goal,(int)TaskId.Pickup,total);
                            Add(Source.Goal,(int)TaskId.Sort,total);
                        }
                        if(state.task<=TaskId.Sort) { phase=(int)TaskId.Sort; break; }
                    }
                    else if(step==TaskId.Pump)
                    {
                        Add(Source.Water,1);
                        Add(Source.Water,3);
                    }
                    else Add(step==TaskId.Door?Source.Button:Source.Goal,phase);
                    phase++;
                }
                // Only a deposited piece completes the pair. Failed trays do not count.
                int added=state.sorted & ~deposited;
                for(int i=0;i<Restoration.Count;i++)
                    if((added&(1<<i))!=0)
                    {
                        Add(Source.Goal,(int)TaskId.Pickup,0,i);
                        Add(Source.Goal,(int)TaskId.Sort,0,i);
                    }
                deposited=state.sorted;
                if(state.Restored) Showing=1;
                return;
            }
            if(finalClosed) return;
            if(state.task>TaskId.Collection && phase==(int)TaskId.Collection)
            {
                Add(Source.Goal,phase);
                phase++;
            }
            while(handoffs<state.delivered)
            {
                Add(Source.Destination,handoffs*2+(handoffs&1));
                handoffs++;
            }
            if(state.ReadyForNextLevel) Showing=2;
        }

        public void Present(int station,IReadOnlyList<(string key,string title)> actions)
        {
            if(Showing!=0 || station<2 || actions.Count==0) return;
            lines.Clear();
            foreach(var item in actions)
                lines.Add(new Row(lines.Count+1,Source.Text,0,0,-1,item.title,item.key));
            Showing=station+1;
        }

        public bool Close()
        {
            if(Showing==0) return false;
            if(Showing==1) firstClosed=true;
            if(Showing==2) finalClosed=true;
            Showing=0;
            lines.Clear();
            return true;
        }
    }

    // An out-and-back drag is never a second tap, even when it ends on its starting card.
    static class StreetNavigation
    {
        public const int Cards=5;

        // Fraction along a projected line from an interior point to the map edge.
        public static float EdgeFraction(float x,float y,float dx,float dy,float halfWidth,float halfHeight)
        {
            float t=1;
            if(dx!=0) t=Math.Min(t,((dx>0?halfWidth:-halfWidth)-x)/dx);
            if(dy!=0) t=Math.Min(t,((dy>0?halfHeight:-halfHeight)-y)/dy);
            return Math.Max(0,t);
        }

        public static bool Opens(int current,int start,int end,bool dragged,bool cancelled) =>
            !dragged && !cancelled && start==current && end==current && current>=0 && current<Cards;

        public static int Preview(int current,int start,int end,float dx,float dy,float threshold,
            bool dragged,bool cancelled)
        {
            if(cancelled) return current;
            if(Math.Abs(dx)>threshold && Math.Abs(dx)>Math.Abs(dy)*1.3f)
                return (current+(dx<0?1:Cards-1))%Cards;
            if(dragged || start!=end || start<0 || start>=Cards) return current;
            return start;
        }
    }

    // A comparison pauses world commands but owns two explicit inputs.
    // Consume the first release synchronously, before another contact can fire.
    sealed class ReviewInput
    {
        public int Decision { get; private set; }=-1;
        public bool Replay { get; private set; }
        public bool Waiting { get; private set; }
        public bool AllowsButtons(bool busy,bool lesson)=>!busy || lesson || Waiting;
        public void Open(int decision)
        {
            refreshes=0;
            Decision=decision;
            Replay=false;
            Waiting=true;
        }
        int refreshes;
        // A missing picture never revokes a comparison or an in-flight press.
        public bool RefreshPictures(bool ready)
        {
            if(!Waiting || ready || refreshes>=2) return false;
            refreshes++;
            return true;
        }
        public bool Release(bool replay)
        {
            if(!Waiting) return false;
            Waiting=false;
            Replay=replay;
            return true;
        }
        public void Reset() { Decision=-1; Waiting=Replay=false; }
    }

    // Own every nested iterator so a suspended film can be cancelled as a
    // unit. Charge the watchdog once per rendered frame, never per child.
    sealed class DecisionPlayback : IDisposable
    {
        readonly Stack<IEnumerator> stack=new();
        float elapsed;
        public DecisionPlayback(IEnumerator root) { stack.Push(root); }

        // RiskStill normally needs one camera frame. A missing thumbnail may
        // fall back to its icon, but must never abort or hold the real review.
        public static IEnumerator OptionalStill(IEnumerator capture,Action<Exception> onFailure) =>
            Optional(capture,onFailure,null);

        // A voluntary repeat has already been seen. Give it a separate
        // deadline so it can return to the open choice before the outer watchdog.
        public static IEnumerator OptionalReplay(IEnumerator replay,Action<Exception> onFailure,Func<float> delta) =>
            Optional(replay,onFailure,delta);

        static IEnumerator Optional(IEnumerator sequence,Action<Exception> onFailure,Func<float> delta)
        {
            var child=new DecisionPlayback(sequence);
            Exception failure=null;
            float seconds=0;
            try
            {
                for(int frame=0;;frame++)
                {
                    object wait;
                    try
                    {
                        if(!child.Next(0,false,out wait)) break;
                        if(delta==null)
                        {
                            if(frame>=4) throw new TimeoutException("Comparison thumbnail stalled");
                        }
                        else if((seconds+=delta())>22)
                            throw new TimeoutException("Voluntary replay stalled");
                    }
                    catch(Exception error) { failure=error; break; }
                    // A restored review may start in Awake. Preserve the still's
                    // end-of-frame fence so the camera renders before disposal.
                    // Replay keeps its independent frame-by-frame time budget.
                    yield return delta==null ? wait : null;
                }
            }
            finally
            {
                try { child.Dispose(); }
                catch(Exception error) { failure??=error; }
                if(failure!=null) onFailure(failure);
            }
        }

        public bool Next(float delta,bool choosing,out object frame)
        {
            frame=null;
            elapsed=choosing?0:elapsed+delta;
            if(elapsed>45) throw new TimeoutException("Decision animation stalled");
            for(int steps=0;stack.Count!=0;steps++)
            {
                if(steps>=128) throw new InvalidOperationException("Film has no frame boundary");
                var current=stack.Peek();
                if(!current.MoveNext()) { (stack.Pop() as IDisposable)?.Dispose(); continue; }
                if(current.Current is IEnumerator child) { stack.Push(child); continue; }
                frame=current.Current;
                return true;
            }
            return false;
        }

        public void Dispose()
        {
            Exception first=null;
            while(stack.Count>0)
            {
                try { (stack.Pop() as IDisposable)?.Dispose(); }
                catch(Exception error) { first??=error; }
            }
            if(first!=null) throw first;
        }
    }

    // Walking past another planter can make it usable. Only a deliberate
    // selection, a tool action or a change in water requirements retargets the pin.
    sealed class GardenFocus
    {
        public int Nearby { get; set; }=1;
        public int Selected { get; private set; }=1;
        public void Select(int index)=>Nearby=Selected=index;
        public int Destination(int[] beds,int water,bool hasCan)=>
            Selected<3 && beds[Selected]==3 && water==0 && hasCan?3:Selected;
    }
}
