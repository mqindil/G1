from pathlib import Path
import os, subprocess, csv, shutil, sys
from PIL import Image
subprocess.run([sys.executable,"ci/ms03/assets.py","--portraits"],check=True)
out=Path("player-proof")
out.mkdir(exist_ok=True)
errors=[]
scenes=['FirstProfile','Arrival','Dig','Bedroom','Kitchen','Staircase','FigPractice']
matrix=[(scene,1280,720,1) for scene in scenes]
stills=True
for scene,w,h,step in matrix+[('Metrics',1280,720,1)]:
    metrics=scene=='Metrics'
    name=f'{scene}{w}-{step}'
    home=Path("profiles",name).resolve()
    home.mkdir(parents=True)
    (home/'.asoundrc').write_text('pcm.!default { type pulse }\nctl.!default { type pulse }\n')
    log=home/'player.log'
    env=dict(os.environ,HOME=str(home),XDG_CONFIG_HOME=str(home/'.config'),CAPTURE_DIR=str(home),LIBGL_ALWAYS_SOFTWARE='1')
    env['METRICS_ONLY']='1' if metrics else '0'
    binary=Path('metrics' if metrics else 'player')/'Street.x86_64'
    if metrics: scene='Arrival'
    try:
        proc=subprocess.run([str(binary),'-screen-fullscreen','0','-screen-width',str(w),
            '-screen-height',str(h),'-force-glcore','-logFile',str(log),'-streetInspect',scene,'-streetStep',str(step)],
            env=env,timeout=600 if scene in ('Arrival','FigPractice','WasteDemo','FirstProfile') else 185)
        if proc.returncode: errors.append(name+' exit '+str(proc.returncode))
    except subprocess.TimeoutExpired: errors.append(name+' timeout')
    lines=log.read_text(errors='replace').splitlines()
    faults=[s[:180] for s in lines if any(k in s for k in ['Exception:', 'Shader error','FMOD failed','Profile fonts unavailable','Missing Arabic UI label:','was not found in the','Failed to initialize graphics'])]
    if faults or not (home/'done').exists():
        errors.append(name+' incomplete or errors')
        for i,line in enumerate(lines):
            if 'Exception:' in line: print('\n'.join(lines[i:i+5])[:900])
    print(name,[s[:170] for s in lines if '[MS02]' in s or 'live frames' in s],faults[:4],flush=True)
    if metrics:
        for p in home.glob('APX*.csv'): shutil.copy(p,out)
        continue
    for p in home.glob('*.png'):
        if Image.open(p).size!=(w,h): errors.append('wrong resolution '+name)
        shutil.copy(p,out/(p.stem+str(w)+'.png'))
for stem in ('Bench','Grandma','Grandpa','Omar','Lobby','ArTitle','Pupil1','Pupil3','Pupil5','Watered','Staircase','ArBedroom','ArKitchen'):
    if not (out/(stem+'1280.png')).exists(): errors.append('missing '+stem)
if (out/"APX.csv").exists():
    rows=list(csv.DictReader((out/"APX.csv").open()))
    assert len(rows)==36
    for mode in ("L-DYN","L-BAKE","L-MIX"):
        group=[r for r in rows if r['variant']==mode]
        assert len({(r["preset"],r["view"]) for r in group})==12
        for key in ("drawCalls","triangles"):
            values=[int(r[key]) for r in group]
            print(mode,key,min(values),max(values))
            if max(values)>(150 if key=='drawCalls' else 220000): errors.append('Budget exceeded '+key)
            if min(values)<=0: errors.append("Unavailable counter "+key)
else: errors.append("Missing APX.csv")
print(errors)
sys.exit(int(bool(errors)))
