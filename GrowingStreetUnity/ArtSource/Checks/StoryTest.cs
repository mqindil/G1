using System;
using System.Text.Json;
using GrowingStreet;

static class StoryTest
{
    static void Check(bool result,string name) { if(!result) throw new Exception(name); }
    public static void Run()
    {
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
        route.Plan(0,3);
        int a=route.Start(0,-3),hops=0;
        Check(a>=0,"route");
        for(;route.Next(a)!=a;a=route.Next(a))
        {
            Check(++hops<80,"loop");
            Check(Math.Abs(PatioRoute.X(a))>2.3f || Math.Abs(PatioRoute.Z(a))>.6f,"blocked");
        }
        Check(PatioRoute.Z(a)==3,"target");
        Console.WriteLine("Story: 6 deposits, 12 retries, 4 handoffs, 110 points, save round trips and obstacle detour passed");
    }
}
