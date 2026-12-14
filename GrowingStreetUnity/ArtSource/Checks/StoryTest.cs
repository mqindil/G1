using System;
using System.Text.Json;
using GrowingStreet;

static class StoryTest
{
    static void Check(bool result,string name) { if(!result) throw new Exception(name); }
    static int Orders(int mask)
    {
        if(mask==63) return 1;
        int paths=0;
        for(int id=0;id<Restoration.Count;id++)
        {
            var state=new Restoration {task=TaskId.Pickup,sorted=mask};
            Check(state.Valid(),"pickup inventory");
            if((mask&(1<<id))!=0)
            {
                Check(!state.Advance(TaskId.Pickup,id),"already sorted");
                continue;
            }
            Check(state.Advance(TaskId.Pickup,id) && state.Valid(),"carry");
            Check(!state.Advance(TaskId.Sort,(id+2)%3) && state.carried==id,"keep on wrong tray");
            Check(state.Advance(TaskId.Sort,id%3) && state.InBin(id) && state.Valid(),"deposit");
            Check((state.task==TaskId.Pool)==(state.Deposits==6),"water unlock");
            paths+=Orders(state.sorted);
        }
        return paths;
    }

    static void RejectInvalidSaves()
    {
        var invalid=new Restoration[]{
            new(){version=2}, new(){task=(TaskId)99}, new(){task=(TaskId)(-1)},
            new(){task=TaskId.Sort,carried=2,sorted=4}, new(){task=TaskId.Sort,carried=6},
            new(){task=TaskId.Pickup,sorted=63}, new(){task=TaskId.Pickup,sorted=-1},
            new(){task=TaskId.Door,sorted=4}, new(){task=TaskId.Home,sorted=62},
            new(){task=TaskId.Visit,sorted=63,delivered=1},
            new(){task=TaskId.Choose,sorted=63,choice=1},
            new(){task=TaskId.Travel,sorted=63,choice=2},
            new(){task=TaskId.Done,sorted=63,delivered=3},
            new(){task=TaskId.Choose,sorted=63,delivered=4}
        };
        foreach(var item in invalid) Check(!item.Valid(),"invalid save accepted "+item.task);
        Console.WriteLine($"Rejected {invalid.Length} invalid checkpoint states");
    }

    public static void Run()
    {
        Check(Orders(0)==720,"all orderings");
        RejectInvalidSaves();
        var save=new JsonSerializerOptions{IncludeFields=true};
        var s=new Restoration();
        void Do(TaskId task,int value=-1)
        {
            Check(s.Advance(task,value),"transition "+task);
            s=JsonSerializer.Deserialize<Restoration>(JsonSerializer.Serialize(s,save),save);
            Check(s.Valid(),"reload "+s.task);
        }
        Check(!s.Advance(TaskId.Sleep),"skip");
        Do(TaskId.Door); Do(TaskId.Garden); Do(TaskId.CleanKit);
        foreach(int i in new[]{3,1,5,2,4,0})
        {
            Do(TaskId.Pickup,i);
            Check(!s.Advance(TaskId.Sort,(i+1)%3),"mixed");
            Do(TaskId.Sort,i%3);
            Check(!s.Advance(TaskId.Pickup,i),"duplicate pickup");
        }
        for(TaskId t=TaskId.Pool;t<=TaskId.Collection;t++)
        {
            Check(!s.TankFull || t>=TaskId.PlantKit,"water");
            Check(s.Points==(t==TaskId.Collection?50:0),"early points");
            Do(t);
        }
        for(int i=0;i<4;i++)
        {
            for(int k=0;k<3;k++)
            {
                Do(TaskId.Choose,1-i%2);
                Check(!s.ServiceRoute,"choice");
                Do(TaskId.Travel);
                Check(s.delivered==i && s.Points==50+15*i && s.TankFull && !s.Complete,"retry");
            }
            Do(TaskId.Choose,i%2);
            Check(s.ServiceRoute && s.delivered==i,"handoff required");
            Do(TaskId.Travel);
            Check(!s.Advance(TaskId.Travel),"duplicate reward");
        }
        Check(s.Complete && s.Effects==15 && !s.TankFull && s.Points==110,"completion");
        var route=new PatioRoute();
        route.Block(0,0,2,.3f);
        Check(route.Plan(0,3),"initial route");
        route.Reset();
        route.Block(0,0,2,.3f);
        Check(!route.Plan(0,3),"reuse identical field");
        int a=route.Start(0,-3),hops=0;
        Check(a>=0,"route");
        for(;route.Next(a)!=a;a=route.Next(a))
        {
            Check(++hops<80,"loop");
            Check(Math.Abs(PatioRoute.X(a))>2.3f || Math.Abs(PatioRoute.Z(a))>.6f,"blocked");
        }
        Check(PatioRoute.Z(a)==3,"target");
        Check(route.Plan(0,4),"new goal");
        route.Reset();
        route.Block(0,0,12,.6f);
        Check(route.Plan(0,4) && route.Start(0,-3)<0,"blocked path");
        route.Reset();
        Check(route.Plan(0,4) && route.Start(0,-3)>=0,"reopen route");
        Console.WriteLine("Story: 720 pickup orders, 6 deposits, 12 retries, 4 handoffs, 110 points, save round trips and obstacle detour passed");
    }
}
