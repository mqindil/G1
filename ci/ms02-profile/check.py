from pathlib import Path
import os, subprocess, csv, shutil, sys
from PIL import Image
out=Path("player-proof")
out.mkdir(exist_ok=True)
errors=[]
standard=[('FirstProfile',1280,720),('Sorting',960,720),('Sorting',1280,720),('Sorting',1600,720),('FigPractice',1280,720),('Cleaning',1280,720),('FigView',1280,720),('Fill',1280,720),('CleaningDemo',1280,720),('PlantingDemo',1280,720),('PumpDemo',1280,720),('WasteDemo',1280,720),('BeanDemo',1280,720),('HarvestDemo',1280,720),('LunchDemo',1280,720),('FirstProfile',960,720),('FirstProfile',1600,720),('MapReturn',1280,720),('Onboarding',1280,720),('MeetOmar',960,720),('MeetOmar',1280,720),('MeetOmar',1600,720),('FirstWalk',1280,720),('FullInventory',1280,720),('Dig',1280,720),('Bedroom',960,720),('Bedroom',1280,720),('Kitchen',1280,720),('FarCurb',1600,720),('FarCurb',1280,720),('Staircase',1280,720),('StairRun',768,432)]
decisions=[('DisposalCards',1280,720,n) for n in range(1,5)]
decisions.extend([('PumpChoice',960,720,1),('FinalReview',1600,720,1)])
existing=[(scene,w,h,[960,1280,1600].index(w)+1 if scene=='Sorting' else 1)
          for scene,w,h in standard]
if os.environ.get('DECISIONS_ONLY')=='true':
    existing=[s for s in existing if s[0]=='WasteDemo' or (s[0]=='Sorting' and s[3]==3)]
# Publish menu captures early enough to review while the full journey is running.
matrix=decisions+existing
if os.environ.get("MENU_PHASE")=="first":
    matrix=[('FirstProfile',1280,720,1),('FirstProfile',1024,768,1),('FirstProfile',2400,1080,1)] + decisions
elif os.environ.get("MENU_PHASE")=="rest":
    matrix=[s for s in matrix if s[:2]!=('FirstProfile',1280) and (s not in decisions or os.environ.get('DECISIONS_ONLY')=='true')]
stills=os.environ.get("STILLS_ONLY")=="true"
if stills:
    matrix=[s for s in matrix if s[0]!="StairRun"]
for scene,w,h,step in matrix:
    name=f'{scene}{w}-{step}'
    home=Path("profiles",name).resolve()
    home.mkdir(parents=True)
    (home/'.asoundrc').write_text('pcm.!default { type pulse }\nctl.!default { type pulse }\n')
    log=home/'player.log'
    env=dict(os.environ,HOME=str(home),XDG_CONFIG_HOME=str(home/'.config'),CAPTURE_DIR=str(home),LIBGL_ALWAYS_SOFTWARE='1')
    try:
        proc=subprocess.run(['./player/Street.x86_64','-screen-fullscreen','0','-screen-width',str(w),
            '-screen-height',str(h),'-force-glcore','-logFile',str(log),'-streetInspect',scene,'-streetStep',str(step)],
            env=env,timeout=450 if scene in ('StairRun','FigPractice','WasteDemo','FirstProfile') else 185)
        if proc.returncode: errors.append(name+' exit '+str(proc.returncode))
    except subprocess.TimeoutExpired: errors.append(name+' timeout')
    lines=log.read_text(errors='replace').splitlines()
    faults=[s[:180] for s in lines if any(k in s for k in ['Exception:', 'Shader error','FMOD failed','Profile fonts unavailable','Missing Arabic UI label:','was not found in the','Failed to initialize graphics'])]
    if faults or not (home/'done').exists():
        errors.append(name+' incomplete or errors')
        for i,line in enumerate(lines):
            if 'Exception:' in line: print('\n'.join(lines[i:i+5])[:900])
    print(name,[s[:170] for s in lines if '[MS02]' in s or 'live frames' in s],faults[:4],flush=True)
    if scene=='StairRun':
        frames=sorted(home.glob('step*.png'))
        if frames:
            for i in range(9): shutil.copy(frames[round((len(frames)-1)*i/8)],out/f'Stairs{i}.png')
            subprocess.run(['ffmpeg','-loglevel','error','-framerate','20','-i',str(home/'step%04d.png'),'-t','30','-pix_fmt','yuv420p','-c:v','libx264',str(out/'stairs.mp4')],check=True)
        if (home/'StairRun.csv').exists():
            shutil.copy(home/'StairRun.csv',out)
            rows=list(csv.DictReader((home/'StairRun.csv').open()))
            ys=[float(r["rootY"]) for r in rows]
            print("Stairs",len(rows)//2,ys[0],min(ys),ys[-1])
            if min(ys)>.16 or ys[-1]<2.77: errors.append('Incomplete flight')
        else: errors.append('Missing trace')
    else:
        if scene=='WasteDemo' and not stills:
            frames=sorted(home.glob('motion*.png'))
            if len(frames)!=172: errors.append('Reuse motion frame count '+str(len(frames)))
            if frames:
                subprocess.run(['ffmpeg','-loglevel','error','-framerate','20','-pattern_type','glob','-i',str(home/'motion*.png'),'-pix_fmt','yuv420p','-c:v','libx264','-movflags','+faststart',str(out/'reuse.mp4')],check=True)
        for p in home.glob('*.png'):
            if p.name.startswith('motion'): continue
            if Image.open(p).size!=(w,h): errors.append('wrong resolution '+name)
            shutil.copy(p,out/(p.stem+str(w)+'.png'))
    if faults: print('Review failures before accepting this capture')
if stills and list(out.glob("*.mp4")):
    errors.append("Unexpected video in screenshot run")
print(errors)
sys.exit(int(bool(errors)))
