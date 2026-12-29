"""Check live story labels against the generated shaped Arabic sheet. Run from GrowingStreetUnity."""
from pathlib import Path
import re,json
from PIL import Image,ImageFont
root=Path("Assets/Scripts")
read=lambda name:(root/(name+".cs")).read_text()
source=read("StoryArabic")
keys=re.findall(r'\["([^"]+)"\] = \d+,',source)
keys=[json.loads('"'+k+'"') for k in keys]
def numbers(name):
    return list(map(int,re.search(name+r'=\{([^}]+)\}',source)[1].split(',')))
origins,widths=numbers('ArabicOrigin'),numbers('ArabicWidth')
assert len(keys)==len(set(keys))==len(origins)==len(widths)
img=Image.open("Assets/Resources/Maadi/StoryAR.png").getchannel("A")
assert img.size==(2048,2048)
heights=numbers("ArabicHeight")
assert len(heights)==len(keys)
occupied=Image.new("1",img.size)
for key,n,w,h in zip(keys,origins,widths,heights):
    x,y=n%2048,n//2048
    assert x+w<=2048 and y+h<=2048,key
    cell=(x,y,x+w,y+h)
    assert not occupied.crop(cell).getbbox(),key
    occupied.paste(1,cell)
    ink=img.crop((x,y,x+w,y+h)).getbbox()
    assert ink and ink[0]>0 and ink[1]>0 and ink[2]<w and ink[3]<h,key
face=ImageFont.truetype("Assets/Resources/Maadi/BarlowCondensed_700Bold.ttf",12)
required={"Continue","Go","What if?","Review","Start Task","Next","Replay","Previous","Pause","Resume","Pick a tray","Try another tray","Try Again","Open the bag","Near","Far","Wait for Grandpa"}
for script,arrays in {
    "StoryHud":["Goals","Actions","StoryNames"], "StreetGuidance":["GuideNames","FamilyNames"],
    "StoryLessons":["ScrapNames","TrayNames"], "StreetDecisions":["WaterGoals","WaterActions","Healthy","Risks"],
    "WasteJourney":["Options","Destinations","Consequences"],"MaadiLobby":["PageNames","Uses"]}.items():
    for name in arrays:
        a=re.search(r'\b'+name+r'\s*=\s*\{(.*?)\}',read(script),re.S)[1]
        labels=list(filter(None,re.findall('"([^"]*)"',a)))
        assert labels
        if name in ("Goals","Actions","GuideNames","WaterGoals","WaterActions","Destinations","Uses"):
            assert all(len(s.split())<=6 for s in labels),name
        if name in ("Goals","WaterGoals","Destinations"):
            for caption in labels:
                assert face.getlength(caption)<=(320-16)*.421*.8,caption
        required.update(labels)
required.update(re.findall(r'new\(Clip\.\w+,"([^"]+)"',read("LessonSequence")))
for script in ("StreetOutcomes","WasteJourney"):
    required.update(re.findall(r'outcomeLabel="([^"]+)"',read(script)))
required.update(re.findall(r'"([^"]+)"',read("StoryLessons").split("LessonFocus(LessonStep step,")[1].split("void ReviewLesson")[0]))
required.update({"What you did","Who will get this envelope?","Room to plant","Our next crop is beans","Omar's envelope"})
for ratio in (16/9,20/9):
    for height in (320,360,720):
        panel=height*.964
        assert panel*.582/4>=44 and panel*.17>=48
        assert .148+.582<.785 and .785+.17<1
        for key in ("Swipe to move","Sort at the station","Go to Grandpa","Find the phone","Fill at the clean tap"):
            i=keys.index(key)
            w=height*ratio*.852*.818*.54
            assert min(height*.049*1.78,panel*.582/4*.98,w*heights[i]/widths[i])>=19,key
# All child-facing strings in the session activities must have shaped twins.
for script,start,end in (("GardenGuide","readonly CornerProject project","float focusUntil"),
                         ("LessonSequence","sealed class CornerProject","static class RiverMotion")):
    region=read(script).split(start,1)[1].split(end,1)[0]
    required.update(x for x in re.findall(r'"([^"\n]+)"',region) if re.match(r"[A-Za-z]",x) and not re.fullmatch("[0-9A-F]{6}",x))
assert not required-set(keys),sorted(required-set(keys))
print(len(keys),"atlas cells and",len(required),"live labels passed. Engine layout and touch still need Android.")

# The shared bilingual directory, numbered rail and surveyed callouts agree.
names=re.findall(r'"([^"]+)"',source.split('LevelNames={')[1].split('}')[0])
assert len(names)==len(set(names))==12 and set(names)<=set(keys)
digits=re.findall(r'"(\d+)"',read("StreetInterface").split("Numbers = {")[1].split("}")[0])
assert digits==list(map(str,range(1,len(names)+1)))
district=read("DistrictMap")
pins=[tuple(map(float,p)) for p in re.findall(r'new\(([-.\d]+)f,([-.\d]+)f\)',district.split('Callouts={')[1].split('}')[0])]
assert len(pins)==len(names)==len(district.split('Approaches={')[1].split('}')[0].split(','))
for i,(x,y) in enumerate(pins):
    assert abs(x)<.5 and -.41<y<.28
    assert all((x-a)**2+(y-b)**2>(.099*1.20)**2 for a,b in pins[:i])
for script in ("MaadiLobby","GardenOverview","DistrictMap"):
    assert not re.search(r'(/10\b|of 10\b|10 stops|StageKeys)',read(script))
# Exercise the default map before any pan. Include asymmetric safe areas and
# test square hit rectangles, not just centre-to-centre distances.
from math import sin, radians
assert "DrawStationPins(r,centre,h*Mathf.Max(1,mapZoom))" in read("GardenOverview")
assert "DrawStationPins(r,board.center,board.height)" in district
assert "Hit(Around(point,size*1.20f),100+i" in district
assert "ProjectMap(StationSite(i))" in district
assert "i==2 && StreetProgress<3" in district and "project.Stop>=0?project.Stop:Approaches[i]" in district
assert list(map(int,district.split("Approaches={")[1].split("}")[0].split(",")))==[-1,-1,0,1,2,4,5,6,8,9,10,12]
for w,h,cut in [(640,360,0),(1600,720,74),(1024,768,0),(2400,1080,105),(1280,720,50)]:
    pad=max(8,min(24,.027*h))
    for inset in (0,cut):
        left,top=inset+pad,pad
        width,height=w-2*pad-cut,h-2*pad
        for live in (False,True):
            scale=height if live else h
            radius=max(19.8,24*h/w)
            cx=left+width/2-3*h/(2*radius) if live else w/2
            cy=top+height/2+1.25*sin(radians(72))*h/(2*radius) if live else h/2
            reach=.099*height*.60
            for i,(x,y) in enumerate(pins):
                px,py=cx+x*scale,cy+y*scale
                assert left+reach<=px<=left+width-reach and top+reach<=py<=top+.785*height,(w,i)
                assert all(max(abs(x-a),abs(y-b))*scale>2*reach for a,b in pins[:i]),(w,i)
                assert py+reach<top+.848*height
                assert px-reach>left+.122*height or py-reach>top+.122*height
                assert px+reach<left+width-.122*height or py-reach>top+.265*height
print("12 unique stations, angled and district default touch bounds passed on five landscape sizes")
sizes=numbers("ArabicSize")
assert len(sizes)==len(keys) and min(sizes)>0
for name in names:
    i=keys.index(name)
    # Minimum Arabic em at 16:9 on the narrower lobby and map cards.
    assert widths[i]*.034/sizes[i] <= 16/9*.339*.932,name
    assert heights[i]*.034/sizes[i] <= .489*.265*.49,name
market=Image.open("Assets/Resources/Maadi/MarketAR.png").getchannel("A")
assert len(numbers("MarketWidth"))==len(numbers("MarketSize"))==32
for i,w in enumerate(numbers("MarketWidth")):
    x,y=i%2*512,i//2*64
    left,_,right,_=market.crop((x,y,x+512,y+64)).getbbox()
    assert 256-w/2<left<right<256+w/2
print("12 Arabic title bounds and 32 market cells passed")
