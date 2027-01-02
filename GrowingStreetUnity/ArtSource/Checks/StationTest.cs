using System;
using System.Linq;
using System.Text.Json;
using GrowingStreet;

static class StationTest
{
    static void Check(bool ok,string name)
    {
        if(!ok) throw new Exception("Station test failed – "+name);
    }

    static CornerProject At(int number,int grade=2)
    {
        var p=new CornerProject();
        p.ResumeFromMeal(true);
        p.Support(grade);
        while(p.Number<number)
        {
            int[] moves=p.Number switch
            {
                3=>grade==6?new[]{0,1,2,3,4,5}:new[]{0,1,3,4,5},
                4=>new[]{0,p.Fit,3,4},
                5=>new[]{0,1,2},
                6=>new[]{0,0,1,2,7},
                7=>grade>=5?new[]{1,3,0,2,3}:grade==4?new[]{0,3,1,3}:new[]{1,3},
                8=>new[]{0,1,3},
                9=>new[]{1,2,4},
                10=>grade>=5?new[]{2,4}:new[]{1,3},
                11=>new[]{1,2,3},
                _=>throw new Exception("Missing playable path C"+p.Number)
            };
            foreach(int move in moves) p.Act(move,p.Revision);
            Check(p.Finished,"play through C"+p.Number);
            var log=new MissionLedger();
            p.CopyTo(log);
            Check(log.Lines.Count>0 && log.Close() && !log.Close(),"confirmed actions");
            p.Advance();
        }
        return p;
    }

    static void C02()
    {
        for(int grade=1;grade<=6;grade++)
        for(int day=1;day<=3;day++)
        {
            var p=new CornerProject();
            p.Support(grade);
            p.StartSoil(0,day);
            int dry=p.Dry;
            p.Act(dry,p.Revision);
            p.Act((dry+1)%p.Samples,p.Revision);
            Check(!p.SoilDone && p.Overflow>=0 && !p.Finished,"wet bed retry");
            Check(p.BedCondition(3)==null,"no answers before practice");
            int old=p.Revision;
            p.StartSoil(0,day);
            Check(p.Overflow>=0 && p.Revision==old,"same exercise resumes");
            p.StartSoil(1,day);
            p.Act(dry,old);
            Check(p.Phase==0 && p.Overflow==-1 && p.Feedback==null && p.Dry==(1+day)%p.Samples,"new plot rejects stale taps");
            p.Act(p.Dry,p.Revision);
            p.StartSoil(1,day+1);
            Check(p.Phase==0 && p.Dry==(2+day)%p.Samples,"new day clears previous reading");
            dry=p.Dry;
            p.Act(dry,p.Revision);
            old=p.Revision;
            p.Act(dry,old);
            p.Act(dry,old);
            if(grade==6)
            {
                Check(p.Dry!=dry && !p.SoilDone,"second observation");
                p.Act(p.Dry,p.Revision);
            }
            Check(p.SoilDone && !p.Finished,"sample cannot grant a harvest");
            for(int stage=0;stage<=6;stage++)
                Check(p.BedCondition(stage)==(stage==3?"Dry soil":stage==4 || stage==5?"Damp soil":null),"read actual crop");
            p.BedAction(("action_harvest","Harvest"),true);
            var card=new MissionLedger();
            p.CopyTo(card); p.CopyTo(card);
            Check(card.Lines.Last().Key=="action_harvest" && card.Showing==3,"harvest receipt");
            p.Advance(); p.Advance();
            Check(p.Number==3,"one harvest");
        }
        Console.WriteLine("C02 passed");
    }

    static void C03()
    {
        foreach(int grade in new[]{1,6})
        {
            var p=new CornerProject();
            p.ResumeFromMeal(false);
            Check(p.Number==2,"no early kitchen");
            p.ResumeFromMeal(true); p.Support(grade);
            void Tap(int i)=>p.Act(i,p.Revision);
            Tap(2); Check(p.Served==0,"extra portion");
            Tap(0); Tap(0); Tap(1);
            if(grade==6) { Check(p.Guests==3,"new guest"); Tap(2); }
            Check(p.Phase==1,"places filled");
            Tap(4); Check(p.Phase==1,"save good food first");
            Tap(3); Tap(6); Check(p.Phase==2,"no food in compost");
            Tap(4); Tap(5); Tap(5);
            Check(p.Finished && p.CompostStarted,"batch started only");
            p.Advance(); p.ResumeFromMeal(true);
            Check(p.Number==4,"meal is not repeated");
        }
        Console.WriteLine("C03 passed");
    }

    static void C04()
    {
        foreach(int grade in new[]{1,6})
        foreach(bool spare in new[]{false,true})
        {
            var p=At(4,grade);
            void Tap(int i)=>p.Act(i,p.Revision);
            Check(p.InRange(-1.55f,.032f,-17.13f) && !p.InRange(1.13f,.032f,-15.49f),"repair aisle only");
            Tap(4); Check(!p.Finished && !p.PegSeated && !p.PegChecked,"no load before inspection");
            Tap(0); Tap(1-p.Fit);
            Check(p.Phase==1 && p.Rejected!=p.Fit,"mismatched piece outside");
            if(spare) Tap(2);
            else
            {
                Tap(p.Fit);
                Check(p.PegSeated && !p.PegChecked,"test fit before fastening");
                Tap(4); Check(!p.BoxReady,"adult first"); Tap(3);
            }
            Check(p.PegChecked && p.PegSeated && !p.BoxReady,"ready for light load");
            Tap(4); Tap(4);
            Check(p.BoxReady && p.Spare==spare && p.Finished,"two safe carriers");
            p.Advance();
            Check(p.BoxReady && p.PegChecked && p.Spare==spare,"retain tested carrier");
        }
        Console.WriteLine("C04 passed");
    }

    static void C05()
    {
        Check(!At(4).Dripping,"no advance warning before returning with the box");
        for(int hz=24;hz<=120;hz+=6)
        {
            float previous=1.04651f;
            bool seen=false;
            for(int i=0;i<hz*CornerProject.DripPeriod;i++)
            {
                float time=(float)i/hz;
                var drop=CornerProject.DripAt(time);
                Check(drop.height<=previous && drop.height>=.88399f,"aerator to sink");
                Check(drop.radius<=.108f && (drop.radius==0 || time>=CornerProject.FallTime),"contained impact");
                if(drop.radius>0) seen=true;
                previous=drop.height;
            }
            Check(seen && Math.Abs(previous-.884f)<.00001f,"visible even muted");
        }
        foreach(bool lampFirst in new[]{false,true})
        foreach(bool delegateBoth in new[]{false,true})
        {
            var p=At(5);
            Check(p.Dripping && !p.Reported && !p.LightOff,"two starting cues");
            if(lampFirst) p.OtherRoom();
            var here=CornerProject.Stops[p.Stop];
            var other=CornerProject.Stops[lampFirst?2:3];
            Check(p.InRange(here.x,0,here.z) && !p.InRange(here.x,2.89f,here.z) &&
                !p.InRange(other.x,0,other.z),"separate dry approach and sink");
            void Tap(int i)=>p.Act(i,p.Revision);
            if(delegateBoth) Tap(3);
            else
            {
                if(lampFirst) { Tap(2); Check(p.Dripping && !p.Reported && p.LightOff,"independent leak"); }
                Tap(2); Check(!p.Finished && p.Stop==2,"no switch at sink");
                Tap(0); Tap(1);
                if(!lampFirst) { Check(!p.LightOff && p.Stop==3,"independent light"); Tap(2); }
            }
            Check(p.Finished && p.Reported && p.LightOff,"two safe actions");
            p.Advance();
            Check(p.Number==6 && p.Dripping && p.Reported && p.LightOff,"report is not a repair");
        }
        Console.WriteLine("C05 passed");
    }

    static void C06()
    {
        foreach(int carrier in new[]{0,1})
        {
            var p=At(6);
            void Tap(int i)=>p.Act(i,p.Revision);
            Tap(carrier); Tap(0); Tap(1); Tap(3); Tap(2); Tap(7);
            Check(!p.Finished && !p.Packed && p.AtSlot(2)==3,"duplicate takes space");
            Check(p.ExtraPencil(2) && !p.ExtraPencil(1),"guide points at just one spare");
            int before=p.Revision;
            Tap(5);
            p.Act(6,before);
            Check(p.AtSlot(2)==3 && !p.ExtraPencil(2),"stale release after removal");
            Tap(2); Tap(7);
            Check(p.Finished && p.Packed && p.Borrowed==(carrier==1),"both carriers and either pencil");
            Tap(4); Check(p.Packed,"completed load locked");
        }
        Console.WriteLine("C06 passed");
    }

    static void C07()
    {
        foreach(bool evening in new[]{false,true})
        {
            var p=At(7);
            p.SampleLight(evening); p.SampleLight(!evening);
            void Tap(int i)=>p.Act(i,p.Revision);
            Tap(0); Tap(3);
            Check(!p.Readable && !p.Finished && p.Evening==evening,"shadow");
            Tap(1); Tap(3);
            if(evening) { Check(!p.Finished,"evening needs light"); Tap(2); Tap(3); }
            Check(p.InvitationReady && p.Finished && p.Lamp==evening,"enough light");
        }
        var day=At(7);
        void Try(int slot)=>day.Act(slot,day.Revision);
        Try(0); Try(2); Try(3);
        Check(day.Feedback=="Move the sign" && !day.Finished,"moving before switching");
        Try(1); Try(3);
        Check(day.Feedback=="Switch off" && day.Readable,"sunlit position");
        Try(2); Try(3);
        Check(day.Finished && !day.Lamp,"daylight only");
        foreach(bool evening in new[]{false,true})
        {
            var compare=At(7,4);
            compare.SampleLight(evening);
            void Tap(int slot)=>compare.Act(slot,compare.Revision);
            Tap(1); if(evening) Tap(2);
            Tap(3);
            Check(!compare.Finished && compare.Feedback=="Shade","fourth grade comparison");
            Tap(0); Tap(3);
            if(!evening) { Tap(1); Tap(3); }
            Check(compare.Finished && compare.Evening==evening,"fixed light");
        }
        var both=At(7,6);
        foreach(int slot in new[]{1,2,3,2,3,0,2,3}) both.Act(slot,both.Revision);
        Check(both.Finished && both.Evening,"two times and surplus light");
        Console.WriteLine("C07 passed");
    }

    static void C08()
    {
        foreach(bool assistance in new[]{false,true})
        {
            var p=At(8);
            void Tap(int i)=>p.Act(i,p.Revision);
            Check(p.InRange(-11.7f,0,2.25f) && !p.InRange(-12.39f,0,2.25f) &&
                !p.InRange(-11.7f,0,3.5f),"safe kerb only");
            Tap(0); Tap(0); Check(!p.SignPlaced && p.Stop==6,"obstruction");
            Tap(assistance?2:1);
            Check(p.WithAdult && !p.Arrived && !p.InRange(-11.7f,0,2.25f) &&
                p.InRange(-18.4f,.098f,2.25f) && !p.InRange(-17.72f,0,2.25f),"crossing exit");
            Tap(3); Check(p.Arrived && p.Assisted==assistance,"adult and clear routes");
            Check(p.Result==(assistance?"Get adult help":"Clear path"),"specific arrival");
            p.Advance();
            Check(p.Number==9 && p.SignPlaced && p.Assisted==assistance,"retain access plan");
        }
        Console.WriteLine("C08 passed");
    }

    static void C09()
    {
        foreach(bool book in new[]{false,true})
        {
            var p=At(9);
            void Tap(int i)=>p.Act(i,p.Revision);
            Tap(0);
            Check(p.SmokePreview && p.PaperWaiting,"the model alone loses paper");
            Tap(0); Tap(5);
            Check(!p.SmokePreview && p.PaperWaiting,"reverse preview");
            Check(p.SeenSmoke && !p.Collected && !p.Booked && p.Phase==0,"comparison is hypothetical");
            Tap(1); Tap(3); Tap(4);
            Check(p.ForAdult && !p.Finished,"not accepted here");
            Tap(2); Tap(book?5:4); Tap(4);
            Check(p.Finished && p.Collected!=book && p.Booked==book,"pending pickup stays pending");
            var log=new MissionLedger();
            p.CopyTo(log);
            Check(log.Lines.Last().Caption==p.Result,"accurate collection receipt");
            p.Advance();
            Check(p.Number==10 && p.PaperWaiting==book,"only collected sheets leave the rack");
        }
        Console.WriteLine("C09 passed");
    }

    static void C10()
    {
        for(int grade=1;grade<=6;grade++)
        for(int station=3;station<=12;station++)
        {
            var jump=new CornerProject();
            jump.Support(grade);
            jump.DebugStation(station);
            Check(jump.Packed==(station>6),"jump bag prerequisite C"+station);
            if(station!=10) continue;
            bool later=grade>=5;
            jump.Act(later?2:1,jump.Revision);
            jump.Act(later?4:3,jump.Revision);
            Check(jump.Rested && jump.Finished,"finish direct C10 G"+grade);
            jump.Advance();
            Check(jump.Number==11 && jump.Packed,"direct C10 to C11");
        }
        Console.WriteLine("60 station jumps and direct C10 completion for six grades passed");
        foreach(int grade in new[]{1,6})
        foreach(bool later in new[]{false,true})
        {
            var p=At(10,grade);
            void Tap(int i)=>p.Act(i,p.Revision);
            Tap(0); Check(!p.Rested && p.Phase==0,"no exposed waiting");
            if(p.ExtremeHeat) { Tap(1); Check(p.Phase==0,"postpone extreme heat"); }
            bool delay=later || p.ExtremeHeat;
            Tap(delay?2:1); Tap(delay?3:4);
            Check(!p.Finished,"confirm the selected plan");
            p.Watch(60);
            Check(p.RestTime==(delay?.08f:0f) && p.WatchTime==0,"local time only");
            for(int j=0;j<45;j++) p.Watch(1f/30);
            Check(!delay || p.RestTime==1.4f,"later slot preview");
            Tap(delay?4:3);
            Check(p.Rested && p.Shaded!=delay && p.Later==delay,"safe rest or return");
            p.Advance();
            Check(p.Number==11 && p.WatchTime==0 && p.Packed,"no free sighting from waiting");
        }
        Console.WriteLine("C10 passed");
    }

    static void C11()
    {
        var live=At(11);
        live.Act(0,live.Revision);
        Check(live.LiveObservation,"return to the real rail");
        for(int i=0;i<25;i++) live.Watch(.03f);
        live.Act(2,live.Revision);
        live.Act(1,live.Revision);
        Check(!live.LiveObservation && live.PictureMode && live.SawBird,"picture after bird");
        live.Act(3,live.Revision);
        Check(live.Finished,"fallback completes without replay");
        for(int i=0;i<1800;i++)
        {
            float t=i/60f;
            var p=CornerProject.RiverFlight(t);
            var q=CornerProject.RiverFlight(t+.001f);
            Check(p.x< -21.7f && p.x> -24.2f && p.y>1.5f,"clear of shore and boat envelopes");
            Check(MathF.Abs((q.x-p.x)*1000-p.vx)<.012f && MathF.Abs((q.z-p.z)*1000-p.vz)<.012f,
                "continuous flight and tangent");
        }
        foreach(bool second in new[]{false,true})
        foreach(bool card in new[]{false,true})
        {
            var p=At(11);
            if(second) p.ChangeView();
            float z=second?1.15f:-.4f;
            Check(p.InRange(-19.46f,.1f,z) && !p.InRange(-20.15f,0,z),"inside rail");
            void Tap(int i)=>p.Act(i,p.Revision);
            Tap(0); p.Watch(60); Tap(2);
            Check(!p.SawBird,"no instant observation on resume");
            if(card) Tap(1); else for(int i=0;i<25;i++) p.Watch(1f/30);
            Tap(2); Tap(3);
            Check(p.SawBird && p.SawPlant && p.Finished,"habitat and movement");
        }
        Console.WriteLine("C11 passed");
    }

    static void C12()
    {
        for(int grade=1;grade<=6;grade++)
        for(int layout=0;layout<2;layout++)
        {
            var p=At(12,grade);
            var point=CornerProject.Stops[p.Stop];
            Check(p.InRange(point.x,0,point.z) && !p.InRange(-19.46f,0,-.4f),"return from Nile");
            Check(!p.InRange(point.x-.50f,0,point.z) && p.InRange(point.x-.35f,0,point.z),"exchange clearance");
            void Tap(int slot)
            {
                int before=p.Revision;
                p.Act(slot,before);
                int after=p.Revision;
                p.Act(slot,before);
                Check(p.Revision==after,"stale submission");
            }
            Tap(0); Tap(6);
            Check(p.Phase==0 && !p.Given,"damp sample refused");
            Tap(1); Tap(3); Tap(6);
            Check(p.Phase==1 && !p.Given,"no unmarked gift");
            Tap(2);
            if(grade>2)
            {
                Tap(1); Tap(1); Tap(1);
                Check(p.Phase==2 && p.Kept+p.Shared==0,"retry all shared");
                Tap(0); Tap(1); Tap(layout);
            }
            Check(p.Phase==3 && p.Kept>0 && p.Shared>0,"reserve and exchange");
            Tap(layout); Tap(0);
            Check(p.Phase==4 && p.CaseStand==(layout==1),"blocked access");
            Tap(1+layout);
            Check(p.ReceptionLeft==(layout==1),"table matches access plan");
            Tap(1);
            if(p.ExtremeHeat) { Check(p.Phase==5,"defer hot day"); Tap(2); }
            Check(p.Phase==6 && !p.Given && !p.Finished,"no early handoff");
            Tap(6); Tap(5);
            Check(!p.Given && p.Phase==6,"no absent visitor");
            for(int frame=0;frame<31;frame++) p.ObserveGuest(false,.25f);
            Check(!p.CanLeavePacket,"too early to leave gift");
            int stale=p.Revision;
            p.ObserveGuest(false,.25f);
            Check(p.CanLeavePacket && !p.Given,"blocked route allows explicit collection");
            p.Act(5,stale);
            Check(!p.Given,"ignore stale waiting input");
            if(layout==0)
            {
                stale=p.Revision;
                p.ObserveGuest(true,.016f);
                p.Act(5,stale);
                Check(!p.Given && !p.CanLeavePacket,"arrival cancels pickup");
                Tap(6);
            }
            else Tap(5);
            Tap(6);
            Check(p.LeftForPickup==(layout==1),"correct transfer route");
            Check(p.Given && p.Phase==7 && !p.Finished,"one envelope");
            Tap(7);
            Check(p.Phase==8 && !p.Finished && !p.SeedlingVisible,"time passes");
            Tap(7);
            var log=new MissionLedger();
            p.CopyTo(log); p.CopyTo(log);
            Check(log.Showing==13 && log.Lines.Count(x=>x.Caption==(layout==0?"Give to the neighbour":"Leave on the table"))==1 &&
                log.Close() && !log.Close(),"one final receipt");
            p.Advance(); p.Advance(); Tap(6); p.CopyTo(log);
            Check(p.Number==12 && p.Visiting && p.Given && p.SeedlingVisible && log.Showing==0,"read-only revisit");
            p.Visit(true);
            Check(p.Stop==0 && !p.InRange(point.x,0,point.z),"walk home");
            p.Visit(false);
            Check(p.Stop==12 && p.Visiting,"revisit route");
            var cold=new CornerProject();
            cold.ResumeFromMeal(true);
            Check(cold.Number==3 && !cold.Given,"session ends at cold start");
        }
        Console.WriteLine("C12 passed six grades, two layouts, retries, transfer, return and cold start");
    }

    public static void Corner()
    {
        C02();
        C03();
        C04();
        C05();
        C06();
        C07();
        C08();
        C09();
        C10();
        C11();
        C12();
        var options=new JsonSerializerOptions{IncludeFields=true};
        string Snapshot(Restoration s)=>JsonSerializer.Serialize(s,options);
        var s=new Restoration{task=TaskId.Pickup};
        var book=new MissionLedger();
        void Read()
        {
            Check(s.Valid(),"valid control state");
            string before=Snapshot(s);
            book.Observe(s);
            int count=book.Lines.Count;
            book.Observe(s);
            Check(count==book.Lines.Count && Snapshot(s)==before,"idempotent read");
        }
        void Do(int input=-1)
        {
            Check(s.Advance(s.task,input),"advance "+s.task);
            Read();
        }
        void Review(int id)
        {
            if(!s.Watched(id)) Check(s.RecordFilm(id),"first review");
            Check(s.CloseReview(id),"confirmation");
            Read();
        }
        Read();
        foreach(int i in new[]{4,1,0,5,2,3})
        {
            Do(i);
            int length=book.Lines.Count;
            Check(!s.Advance(TaskId.Sort,(i+1)%3),"refuse wrong bin");
            Read();
            Check(book.Lines.Count==length,"wrong tray omitted");
            Do(i%3);
            Check(book.Lines[^1].Piece==i && book.Lines[^2].Piece==i,"confirmed pickup order");
        }
        Do();
        int atPool=book.Lines.Count;
        Do(1); Do(4); Do(0); Do(2);
        Check(book.Lines.Count==atPool,"no preview, route or incomplete pump");
        Do(3); Review(4);
        while(!s.Restored) Do();
        Check(book.Showing==1 && s.Points==50,"tree summary");
        var cold=new MissionLedger();
        cold.Observe(new Restoration{task=TaskId.Visit,sorted=63});
        Check(cold.Lines.Count(x=>x.Count=="×6")==2 && cold.Lines.All(x=>x.Piece<0),"cold summary");
        string tree=Snapshot(s);
        Check(book.Close() && !book.Close() && tree==Snapshot(s),"close once");
        Do();
        for(int i=0;i<4;i++)
        {
            int n=book.Lines.Count;
            Do(1-(i&1)); Do(); Do(i&1);
            Check(book.Lines.Count==n,"wrong and Go do not count");
            Do();
            Check(book.Lines.Count==n+1 && book.Showing==0,"one confirmed handoff");
            Review(i);
        }
        string end=Snapshot(s);
        Check(book.Showing==2 && s.Points==110 && book.Close() && !book.Close(),"delivery summary");
        Read();
        Check(book.Showing==0 && end==Snapshot(s),"read-only closure");
        var restored=new MissionLedger();
        restored.Observe(s);
        Check(restored.Showing==0,"no phantom completion");
        Console.WriteLine("C01 passed receipts, six paired deposits, cold counts, five detours and double close");
    }
}
