"""Check the rendered illustration interior, without relying on taps, titles or badges."""
from pathlib import Path
from PIL import Image, ImageStat, ImageChops
import csv

def interior(im):
    w,h=im.size
    if w<80 or h<50:
        raise ValueError("thumbnail too small")
    # Drop rounded borders, top corner badges and the caption outside the image.
    core=im.crop((w//6,h//5,w*5//6,h*5//6))
    if 'A' in core.getbands() and ImageStat.Stat(core.getchannel('A')).mean[0]<235:
        raise ValueError('transparent illustration')
    return core.convert('RGB').resize((64,40),Image.Resampling.BILINEAR)

def check(im):
    core=interior(im)
    gray=core.convert('L')
    stats=ImageStat.Stat(gray)
    adjacent=ImageChops.difference(gray,ImageChops.offset(gray,1,0))
    edges=sum(adjacent.crop((1,0,64,40)).histogram()[16:])
    if stats.stddev[0]<13 or edges<60:
        raise ValueError(f'empty or featureless illustration, deviation {stats.stddev[0]:.1f}, edges {edges}')
    return core

def compare(im,ref):
    got=check(im)
    delta=ImageStat.Stat(ImageChops.difference(got,check(ref))).mean
    if sum(delta)/3>38:
        raise ValueError(f'wrong or covered art, mean difference {delta}')

def validate(home,art,grade):
    for phase in ('Choice','Compare'):
        name=f'G{grade}-{phase}'
        with (home/(name+'.csv')).open() as f:
            rects=[tuple(map(int,r)) for r in csv.reader(f)]
        if len(rects)!=2 or len(set(rects))!=2:
            raise ValueError(name+' must show two distinct images')
        with Image.open(home/(name+'.png')) as screen:
            for slot,(x,y,right,bottom) in enumerate(rects):
                if not (0<=x<right<=screen.width and 0<=y<bottom<=screen.height):
                    raise ValueError(name+' clipped card '+str(slot))
                with Image.open(art/f'D4_{slot}.png') as ref:
                    compare(screen.crop((x,y,right,bottom)),ref)
        print('PASS painted choice interiors',name,flush=True)

def assets(root):
    seen=set()
    for decision in range(5):
        for slot in range(2):
            path=root/f'D{decision}_{slot}.png'
            with Image.open(path) as im:
                try:
                    key=check(im.convert('RGBA')).tobytes()
                    if key in seen:
                        raise ValueError('duplicate illustration')
                    seen.add(key)
                except ValueError as e:
                    raise ValueError(str(path)+' '+str(e)) from e
    print('PASS ten distinct nonempty decision illustrations')

def regression():
    from PIL import ImageDraw
    for color in ('#000000','#ffffff','#dbece1','#769bbb','#ff00ff','#00000000'):
        sample=Image.new('RGBA',(384,240),color)
        ImageDraw.Draw(sample).ellipse((4,4,53,50),fill='orange')
        try:
            check(sample)
        except ValueError:
            continue
        raise AssertionError('accepted blank card '+color)
    print('PASS rejected black, white, tint, sky, magenta and transparent cards with a badge')

if __name__=='__main__':
    regression()
    assets(Path('GrowingStreetUnity/Assets/Resources/Decisions'))
