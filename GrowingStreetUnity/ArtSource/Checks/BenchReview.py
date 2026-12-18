"""From GrowingStreetUnity run python3 ArtSource/Checks/BenchReview.py [--render] [--trays].
Exercise the production bench, tray and C03–C06, C09 and C12 models with .NET 8, then optionally
inspect its triangles under Blender studio lighting. No Unity execution.
"""
from pathlib import Path
import json
import subprocess
import sys
import tempfile


def inspect(directory):
    def fragment(source, start, end):
        text = Path('Assets/Scripts', source+'.cs').read_text()
        a = text.index(start)
        return text[a:text.index(end, a)]

    # The real mesh writer supplies the triangles. Only vector math and colour
    # encoding are substituted. Let the state machine make both carriers.
    geometry = fragment("MarketTrip", "        static void RepairJoinery", "        static bool BlocksGate")
    geometry = geometry.replace("Vector3.up", "Vector3.UnitY").replace("Vector3.back", "(-Vector3.UnitZ)")
    mesh = fragment("StreetMesh", "        readonly List<Vector3>", "        public void WriteTo")
    mesh = mesh.replace("Vector3.up", "Vector3.UnitY").replace("Vector3.back", "(-Vector3.UnitZ)")
    geometry += fragment("Bedroom", "            static void ServeTable", "            void SyncMeal")
    geometry += fragment("Bedroom", "            static void PackTray", "            void SyncInvitation")
    geometry += fragment("RecoveryYard", "        static void DrawSeedCarrier", "        void SyncExchange")
    geometry += fragment("StreetWalks", "        static void CollectionRack", "        float nextSurvey")
    src = """
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Linq;
using System.Text.Json;
using Mathf=System.MathF;
using Color32=System.String;
namespace GrowingStreet {
class StreetMesh {
""" + mesh + """
    static string ColorOf(string s)=>s;
""" + geometry + """
    static void Main(){
        for(int grade=1;grade<=6;grade++) foreach(int first in new[]{0,1}){
            var table=new CornerProject();
            table.Support(grade);
            table.ResumeFromMeal(true);
            int Serve(int slot){
                table.Act(slot,table.Revision);
                var m=new StreetMesh();
                ServeTable(m,table);
                foreach(var p in m.points){
                    if(p.X<1.1035f || p.X>1.8425f || p.Z<-.0145f || p.Z>1.0645f || p.Y<.74499f ||
                        (MathF.Abs(p.X-1.466f)<.149f && MathF.Abs(p.Z-.525f)<.1235f))
                        throw new Exception("table edge or fruit bowl");
                }
                for(int i=0;i<table.Guests;i++){
                    bool late=i==2;
                    var food=m.points.Where(p=>MathF.Abs(p.X-(late?1.202f:1.478f))<.09f &&
                        MathF.Abs(p.Z-(late?.524f:.524f+(2*i-1)*.305f))<.09f && p.Y>(late?.7631f:.7741f));
                    if(food.Any()!=((table.Served&(1<<i))!=0)) throw new Exception("missing or duplicated serving");
                }
                return m.Count;
            }
            if(Serve(2)!=0)throw new Exception("uninvited guest");
            int one=Serve(first);
            if(one<=0 || Serve(first)!=one || Serve(1-first)<=one)throw new Exception("guest count");
            if(grade==6 && (table.Guests!=3 || Serve(2)<=one*2))throw new Exception("late guest");
            int closed=Serve(3);
            if(Serve(4)!=closed || Serve(5)<=closed || !table.CompostStarted)throw new Exception("separation");
        }
        Console.WriteLine("C03 dish clearance, 6 grades, both orders, repeats, late place, peel and dry layer passed");
        foreach(int grade in new[]{1,2}) foreach(bool spare in new[]{false,true}){
            var model=new CornerProject();
            model.Support(grade);
            model.ResumeFromMeal(true);
            foreach(var i in new[]{0,1,3,4,5}) model.Act(i,model.Revision);
            model.Advance();
            if(model.Number!=4) throw new Exception("did not reach C04");
            string Snapshot(){
                var m=new StreetMesh();
                RepairJoinery(m,null);
                int start=m.Count;
                RepairJoinery(m,model);
                var box=m.points.Skip(start);
                if(MathF.Abs(box.Min(p=>p.Y)-.04f)>.00001f || box.Max(p=>p.X)>.92f ||
                   box.Min(p=>p.X)-.21f<=-.1175f || box.Any(p=>MathF.Abs(p.Z)>.27f))
                    throw new Exception("load test left worktop or struck rack");
                var data=new { v=m.points.Select(p=>new[]{p.X,p.Y,p.Z}), c=m.colors, t=m.triangles };
                foreach(var p in m.points)
                    if(MathF.Abs(p.X)>.921f || p.Z<-.27f || p.Z>.34f || p.Y>1.08f || p.Y<-.76f)
                        throw new Exception("outside market joinery");
                if(m.triangles.Count/3>1600) throw new Exception("triangle budget");
                for(int j=0;j<m.triangles.Count;j+=3){
                    Vector3 P(int i)=>m.points[m.triangles[j+i]];
                    if(Vector3.Cross(P(1)-P(0),P(2)-P(0)).LengthSquared()<1e-11f)
                        throw new Exception("degenerate face");
                }
                return JsonSerializer.Serialize(data);
            }
            void Tap(int i)=>model.Act(i,model.Revision);
            string before=Snapshot();
            Tap(0); Tap(1-model.Fit);
            if(before!=Snapshot())throw new Exception("wrong piece changed the box");
            if(spare) Tap(2);
            else {
                Tap(model.Fit);
                string seated=Snapshot();
                Tap(3);
                if(seated==before || seated==Snapshot())throw new Exception("missing fit state");
            }
            string fastened=Snapshot();
            Tap(4);
            string loaded=Snapshot();
            if(before==fastened || loaded==fastened || !model.BoxReady)throw new Exception("missing load");
            System.IO.File.WriteAllText($"case{grade}-{spare}.json",loaded);
            Console.WriteLine($"Grade {grade}, spare {spare}, loose, checked and loaded geometry passed");
            model.Advance();
            Tap(3);
            model.Advance();
            if(model.Number!=6) throw new Exception("did not reach packing");
            Tap(spare?1:0);
            string Tray(){
                var m=new StreetMesh();
                PackTray(m,model,grade==2);
                if(m.points.Min(v=>v.Y)!=0 || m.points.Any(v=>MathF.Abs(v.X)>.145f ||
                    v.Y>.22f || MathF.Abs(v.Z)>.08f)) throw new Exception("outside shelf");
                for(int j=0;j<m.triangles.Count;j+=3){
                    Vector3 P(int i)=>m.points[m.triangles[j+i]];
                    if(Vector3.Cross(P(1)-P(0),P(2)-P(0)).LengthSquared()<1e-14f)
                        throw new Exception("invalid packing triangle");
                }
                return JsonSerializer.Serialize(new { v=m.points.Select(p=>new[]{p.X,p.Y,p.Z}),
                    c=m.colors, t=m.triangles });
            }
            string empty=Tray();
            Tap(0); Tap(1);
            string pair=Tray();
            Tap(3);
            string excess=Tray();
            if(!model.ExtraPencil(2) || model.ExtraPencil(1) || empty==pair || pair==excess)
                throw new Exception("crowding feedback");
            Tap(2);
            if(excess!=Tray()) throw new Exception("overfilled tray");
            Tap(6);
            if(pair!=Tray()) throw new Exception("failed removal");
            Tap(2); Tap(7);
            if(!model.Finished || excess==Tray()) throw new Exception("missing bottle");
            var packed=new StreetMesh();
            PackTray(packed,model,grade==2);
            float expected=grade==2?-.09f:.09f;
            if(packed.points.Where(v=>v.Y>.21f).Any(v=>MathF.Abs(v.X-expected)>.019f))
                throw new Exception("bottle and on-screen slot order disagree");
            if(grade==1) System.IO.File.WriteAllText($"tray-{spare}.json",Tray());
            Console.WriteLine($"C06 borrowed {spare}, load, overflow, removal and refill passed");
            model.Advance(); Tap(1); Tap(3);
            model.Advance(); Tap(0); Tap(1); Tap(3);
            model.Advance();
            if(model.Number!=9) throw new Exception("missing service");
            int Sheets(){
                var rack=new StreetMesh();
                CollectionRack(rack,model);
                if(rack.points.Any(p=>p.X<-.072f || p.X>.068f || p.Z<-.29f || p.Z>.29f || p.Y<.71f))
                    throw new Exception("collection outside rail mount");
                return rack.colors.Count(c=>c=="E6C084");
            }
            Tap(0);
            if(Sheets()==0) throw new Exception("preview removed paper");
            Tap(1); Tap(2); Tap(spare?5:4);
            if((Sheets()>0)!=spare) throw new Exception("collection and receipt differ");
            Console.WriteLine($"C09 physical pocket, booking {spare} passed");
            model.Advance(); Tap(1); Tap(3);
            model.Advance(); Tap(1); Tap(2); if(grade>1) Tap(3);
            model.Advance(); Tap(1); Tap(2); Tap(spare?1:0); Tap(grade);
            if(model.Number!=12 || model.Phase!=5) throw new Exception("missing layout");
            var stand=new StreetMesh();
            DrawSeedCarrier(stand,model);
            if(stand.points.Any(p=>MathF.Abs(p.X)>.29f || MathF.Abs(p.Z)>.58f ||
                (model.ReceptionLeft?p.Z:-p.Z)<.12f || p.Y<0))
                throw new Exception("tray intrudes on handover");
            Console.WriteLine($"C12 layout {grade}, case {spare} passed");
        }
    }
}}
"""
    scripts = Path("Assets/Scripts")
    for stem in ("LessonSequence","Restoration","StreetNavigation","PatioRoute","GardenReach"):
        (directory/(stem+'.cs')).write_bytes((scripts/(stem+'.cs')).read_bytes())
    (directory/'Inspect.cs').write_text(src)
    (directory/'Bench.csproj').write_text("""<Project Sdk="Microsoft.NET.Sdk">
<PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework>
<LangVersion>9</LangVersion><NoWarn>CS0649</NoWarn></PropertyGroup></Project>""")
    subprocess.run(['dotnet','run','--project','Bench.csproj'],cwd=directory,check=True)


def render(path):
    import bpy
    from mathutils import Vector
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene=bpy.context.scene
    scene.render.engine='CYCLES'
    scene.cycles.samples=16
    scene.cycles.use_denoising=False
    scene.world=bpy.data.worlds.new('Studio')
    scene.world.color=(.56,.5,.41)
    scene.render.resolution_x=900
    scene.render.resolution_y=720
    data=json.loads(path.read_text())
    trays=path.name.startswith('tray')
    if trays:
        other=json.loads(path.with_name('tray-True.json').read_text())
        data['t'].extend(i+len(data['v']) for i in other['t'])
        data['c'].extend(other['c'])
        data['v']=[[x-.17,y,z] for x,y,z in data['v']]+[[x+.17,y,z] for x,y,z in other['v']]
    m=bpy.data.meshes.new('Packing' if trays else 'Repair bench')
    t=data['t']
    m.from_pydata([(x,-z,y) for x,y,z in data['v']],[],[t[i:i+3] for i in range(0,len(t),3)])
    m.update()
    scene.collection.objects.link(bpy.data.objects.new('Bench',m))

    def material(c):
        if c not in bpy.data.materials:
            mat=bpy.data.materials.new(c)
            mat.diffuse_color=(*[(u/255)**2.2 for u in bytes.fromhex(c)],1)
        return bpy.data.materials[c]

    for c in sorted(set(data['c'])):
        m.materials.append(material(c))
    for face in m.polygons:
        face.material_index=m.materials.find(data['c'][face.vertices[0]])
    print(len(m.polygons),'triangles')
    # Surrounding static support and back board from StreetDetails.Build.
    supports=[((0,0,-.38),(1.84,.54,.76),'A87548'),((0,.24,.56),(1.77,.044,1.04),'83523B'),
                  ((0,0,-.81),(8,8,.1),'DABF9C')]
    if trays:
        supports=[((0,0,-.025),(2,2,.05),'CB985F')]
    for p,d,c in supports:
        bpy.ops.mesh.primitive_cube_add(size=1,location=p)
        bpy.context.object.scale=d
        bpy.context.object.data.materials.append(material(c))
    def aim(ob):
        ob.rotation_euler=(Vector((0,0,.085 if trays else .28))-ob.location).to_track_quat('-Z','Y').to_euler()
    bpy.ops.object.light_add(type='AREA',location=(-2,-3,4))
    light=bpy.context.object
    light.data.energy=340
    light.data.size=3
    aim(light)
    bpy.ops.object.camera_add(location=(.14,.88,.45) if trays else (.79,-2.96,1.01))
    scene.camera=bpy.context.object
    aim(scene.camera)
    scene.camera.data.lens=45
    scene.render.image_settings.file_format='JPEG'
    name='packing-trays' if trays else 'repair-bench'
    scene.render.filepath=str(Path('../docs/validation/'+name+'.jpg').resolve())
    bpy.ops.render.render(write_still=True)


if __name__=='__main__':
    if '--bench-json' in sys.argv:
        render(Path(sys.argv[-1]))
    else:
        with tempfile.TemporaryDirectory() as tmp:
            directory=Path(tmp)
            inspect(directory)
            if '--trays' in sys.argv:
                subprocess.run(['blender','-b','--python-exit-code','1','-P',__file__,'--',
                                '--bench-json',str(directory/'tray-False.json')],check=True)
            if '--render' in sys.argv:
                subprocess.run(['blender','-b','--python-exit-code','1','-P',__file__,'--',
                                '--bench-json',str(directory/'case1-False.json')],check=True)
