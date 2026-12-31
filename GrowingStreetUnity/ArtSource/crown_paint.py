"""Make the repeatable opaque leaf wash from original brush strokes."""
from pathlib import Path
import random, tempfile, subprocess
rng=random.Random(7423)
out=Path(__file__).resolve().parents[1]/'Assets/Resources/Maadi/LeafWash.png'
svg=['<svg xmlns="http://www.w3.org/2000/svg" width="256" height="256"><rect width="256" height="256" fill="#737d66"/>']
for layer,count in enumerate([96,215,370]):
    for i in range(count):
        x,y=rng.randrange(256),rng.randrange(256)
        rot=rng.randrange(-60,60)
        size=rng.uniform(.55,1.15)*[2.1,1.36,.78][layer]
        ink=rng.choice(["526558","96a576","d4d693","d5ac6c","83976e","f1e39c","475a4b"])
        for a in [x,x-256 if x>128 else x+256]:
            for b in [y,y-256 if y>128 else y+256]:
                if not(-34<a<290 and -34<b<290):continue
                svg.append(f'<g transform="translate({a} {b}) rotate({rot}) scale({size})"><path fill="#{ink}" opacity=".76" d="M-14 2Q-6-9 13-2Q6 7-5 5Z"/><path fill="#fbe29f" opacity=".44" d="M-12 1Q-6-7 8-2Q-4-3-12 1"/></g>')
with tempfile.TemporaryDirectory() as d:
    f=Path(d)/'dabs.svg'
    f.write_text(''.join(svg)+'</svg>')
    subprocess.run(['inkscape',str(f),'--export-filename='+str(out)],check=True)
