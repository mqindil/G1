from pathlib import Path
from PIL import Image, ImageStat
import sys
folder=Path(sys.argv[1])
folder.mkdir(exist_ok=True)
rows=[]
failed=False
for name in sys.argv[2:]:
    p=folder/(name+'.png')
    if not p.is_file():
        rows.append(name+' missing')
        failed=True
        continue
    im=Image.open(p).convert('RGB')
    gray=im.convert('L')
    n=im.width*im.height
    black=sum(gray.histogram()[:10])/n
    solid=max(count for count,c in im.getcolors(n))/n
    mean=ImageStat.Stat(gray).mean[0]
    bad=black>.95 or solid>.95 or mean<5 or mean>250
    rows.append(f'{name} {im.width}x{im.height} black={black:.3%} dominant={solid:.3%} mean={mean:.2f} '+('FAIL' if bad else 'OK'))
    failed |= bad
print('\n'.join(rows))
(folder/'metrics.txt').write_text('\n'.join(rows)+'\n')
sys.exit(int(failed))
