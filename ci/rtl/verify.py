"""Check text separately from the deliberately flat background."""
from PIL import Image, ImageStat
from pathlib import Path
import sys
folder=Path(sys.argv[1])
im=Image.open(folder/'RTL.png').convert('RGB')
assert im.size==(1440,640)
n=im.width*im.height
gray=im.convert('L')
dominant=max(count for count,_ in im.getcolors(n))/n
black=sum(gray.histogram()[:10])/n
mean=ImageStat.Stat(gray).mean[0]
rows=[f'RTL {im.width}x{im.height} black={black:.3%} dominant={dominant:.3%} mean={mean:.2f}']
ok=black<.95 and .80<dominant<.995 and 5<mean<250
for label,y0,y1 in [('Arabic',120,310),('English',320,510)]:
    area=im.crop((0,y0,1440,y1))
    pixels=area.getdata()
    bright=[i for i,(r,g,b) in enumerate(pixels) if r>190 and g>150 and (b>190 if label=='Arabic' else b<150)]
    xs=[i%1440 for i in bright]
    width=max(xs)-min(xs)+1 if xs else 0
    rows.append(f'{label} ink={len(xs)} span={width}')
    ok &= 2500<len(xs)<70000 and 550<width<1400
rows.append('OK' if ok else 'FAIL')
print('\n'.join(rows))
(folder/'metrics.txt').write_text('\n'.join(rows)+'\n')
sys.exit(int(not ok))
