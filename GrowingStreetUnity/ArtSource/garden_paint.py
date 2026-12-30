"""Original seamless gouache marks for the courtyard. Run from project root."""
import random,subprocess,tempfile,pathlib
def paint(name,base,palette,soil=False):
    rng=random.Random(163)
    paths=[]
    for n,length in ((150,49),(680,12),(430,6)):
        for i in range(n):
            x,y=rng.randrange(512),rng.randrange(512)
            r=rng.randrange(15,125) if not soil else rng.randrange(180)
            w=rng.randrange(length//2,length*2)
            h=int(w*(.61 if length==49 else .38))
            color=rng.choice(palette)
            form=f'M-{w} 0Q-{w} -{h} 0 -{h}L{w} 0Q{w//2} {h} 0 {h}Z' if soil or length==49 else f'M-{w} 0 Q0 -{h} {w} 0 Q0 1 -{w} 0M0 1Q{w//2} 0 {w} {h}Z'
            for dx in [-512,0,512]:
                for dy in [-512,0,512]:
                    if -w<=x+dx<512+w and -w<=y+dy<512+w:
                        paths.append(f'<path transform="translate({x+dx} {y+dy}) rotate({r})" d="{form}" fill="#{color}" opacity="{.24 if length==49 else .5}"/>')
    with tempfile.TemporaryDirectory() as d:
        f=pathlib.Path(d)/'swatches.svg'
        f.write_text('<svg xmlns="http://www.w3.org/2000/svg" width="512" height="512"><rect width="512" height="512" fill="#'+base+'"/>'+''.join(paths)+'</svg>')
        target='Assets/Resources/Maadi/'+name+'.png'
        subprocess.run(['inkscape',str(f),'--export-filename='+target],check=True)
        subprocess.run(['convert',target,'-strip','+dither','-colors','24',target],check=True)
paint('Meadow','abc15d',['718743','d3d67b','9aaf40','76984b','edf09c','627541'])
paint('Sienna','956344',['5b3929','683b27','da9966','a97150','73492f','efba86'],True)
