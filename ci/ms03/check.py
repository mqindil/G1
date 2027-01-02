from pathlib import Path
import os, subprocess, csv, shutil, sys, time
from PIL import Image
import choice_pixels
art=Path("GrowingStreetUnity/Assets/Resources/Decisions")
choice_pixels.regression()
choice_pixels.assets(art)
subprocess.run([sys.executable,"ci/ms03/assets.py","--portraits"],check=True)
out=Path("player-proof")
out.mkdir(exist_ok=True)
errors=[]
focused=os.environ.get('MS03_PAIRS')=='1'
scenes=['FirstProfile','Arrival'] if focused else ['FirstProfile','Arrival','Dig','Bedroom','Kitchen','Staircase','FigPractice']
matrix=[(scene,1280,720,1) for scene in scenes]
compare=Path("crown-baseline/GrowingStreetUnity/Assets").exists()
pairs=['Lobby','L-DYNHouseSunset','L-DYNYardMorning','Crown','Pupil1','Pupil3','Pupil5','Grandma','Grandpa','Omar']
if focused and not compare: raise RuntimeError("Missing comparison baseline")
if compare: matrix.extend([('OldFirstProfile',1280,720,1),('OldArrival',1280,720,1)])

home_compare=Path("home-baseline/GrowingStreetUnity/Assets").exists()
home_pairs=['Upper','Veranda','VerandaMorning','Grandma','GrandmaFar','DigPlay','CoverPlay','ArHud','EnHud','ArPrompt','EnPrompt','ArLetter','EnLetter','Drain','Order','Sow','WaterMeter','Rows','ArRoute','EnRoute']
if home_compare:
    matrix.extend([('Old'+scene,1280,720,1) for scene in ['Bedroom','Arrival','Dig']])

def run_player(args,env,home,name,scene):
    journal=home/'shots.txt'
    start=last=time.monotonic()
    phase="startup"
    seen=0
    limit=120
    total=600
    if focused:
        total=420 if env["METRICS_ONLY"]=="1" else 240 if scene=="Arrival" else 180
    print(f"{name} launch, startup={limit}s, profile={total}s")
    with subprocess.Popen(args,env=env) as proc:
        while True:
            now=time.monotonic()
            events=journal.read_text().split('\n')[:-1] if journal.exists() else []
            for event in events[seen:]:
                print(f"{name} +{now-start:6.1f}s ({now-last:4.1f}s) {event}",flush=True)
                # Readback must finish inside the same budget as camera settling.
                if not event.startswith("read ") or not phase.startswith("begin "):
                    last=now
                phase=event
                limit=20 if event.startswith("quit ") else 90 if focused else 180
            seen=len(events)
            if proc.poll() is not None:
                print(f"{name} exit={proc.returncode} elapsed={now-start:.1f}s")
                if proc.returncode: errors.append(f'{name} exit {proc.returncode}')
                return
            if now-start>total or now-last>limit:
                msg=f'{name} timeout after {now-start:.1f}s, last event {phase}, stalled {now-last:.1f}s'
                print("::error::"+msg,flush=True)
                errors.append(msg)
                proc.terminate()
                try: proc.wait(timeout=5)
                except subprocess.TimeoutExpired:
                    proc.kill()
                    proc.wait()
                return
            time.sleep(.2)

if home_compare:
    matrix.append(('DayMetrics',1280,720,1))
    matrix[0:0]=[(name,1280,720,g) for g in (1,6) for name in ('Onboarding','Reopen')]
for scene,w,h,step in matrix+[('Metrics',1280,720,1)]:
    metrics=scene in ('Metrics','DayMetrics')
    name=f'{scene}{w}-{step}'
    home=Path("profiles",name).resolve()
    home.mkdir(parents=True,exist_ok=False)
    (home/'.asoundrc').write_text('pcm.!default { type pulse }\nctl.!default { type pulse }\n')
    log=home/'player.log'
    env=dict(os.environ,HOME=str(home),XDG_CONFIG_HOME=str(home/'.config'),CAPTURE_DIR=str(home),LIBGL_ALWAYS_SOFTWARE='1')
    env['METRICS_ONLY']='1' if metrics else '0'
    binary=Path('metrics' if metrics else 'player')/'Street.x86_64'
    if scene in ('Onboarding','Reopen'):
        env['TEST_SAVE']=str(Path('profiles','disk'+str(step)).resolve())
        env['REOPEN']='1' if scene=='Reopen' else '0'
        scene='Onboarding'
    prior=scene.startswith('Old')
    env['PRIOR_CROWN']='1' if prior and compare else '0'
    env['PRIOR_HOME']='1' if prior and home_compare else '0'
    env['HOME_PAIR']='1' if home_compare and scene.removeprefix('Old') in ('Bedroom','Arrival','Dig','DayMetrics','Metrics') else '0'
    if prior: scene=scene[3:]
    if metrics: scene='Dig' if scene=='DayMetrics' else 'Arrival'
    run_player([str(binary),'-screen-fullscreen','0','-screen-width',str(w),
        '-screen-height',str(h),'-force-glcore','-logFile',str(log),'-streetInspect',scene,'-streetStep',str(step)],
        env,home,name,scene)
    lines=log.read_text(errors='replace').splitlines() if log.exists() else []
    if (home/'shots.txt').exists(): shutil.copy(home/'shots.txt',out/(name+'-shots.txt'))
    faults=[s[:180] for s in lines if any(k in s for k in ['Exception:', 'Shader error','FMOD failed','Profile fonts unavailable','Missing Arabic UI label:','was not found in the','Failed to initialize graphics'])]
    if faults or not (home/'done').exists():
        errors.append(name+' incomplete or errors')
        for i,line in enumerate(lines):
            if 'Exception:' in line: print('\n'.join(lines[i:i+5])[:900])
    print(name,[s[:170] for s in lines if '[MS02]' in s or 'live frames' in s],faults[:4],flush=True)
    if errors:
        print(name,'last player messages:',[s[:200] for s in lines[-12:] if not any(
            k in s.lower() for k in ('token','license','password','email','https:','secret','credential'))])
    if metrics:
        for p in home.glob('APX*.csv'): shutil.copy(p,out)
        continue
    if name.startswith("Onboarding"):
        try:
            choice_pixels.validate(home,art,step)
        except (ValueError,OSError) as exc:
            errors.append(f'{name} choice pixels failed {exc}')
        for bounds in home.glob('G*-C*.csv'):
            shutil.copy(bounds,out)
        for clip in home.glob("G*-motion.csv"):
            shutil.copy(clip,out)
            for record in clip.read_text().splitlines():
                frame=record.split(',')[0]
                shutil.copy(home/frame,out)
    for p in home.glob('*.png'):
        if Image.open(p).size!=(w,h): errors.append('wrong resolution '+name)
        if prior and p.stem not in (home_pairs if home_compare else pairs): continue
        prefix='Before-' if prior else ''
        shutil.copy(p,out/(prefix+p.stem+str(w)+'.png'))
    if errors and scene!='Onboarding' and not (home/'done').exists(): break
if home_compare:
    for g in (1,6):
        journal=out/f'Onboarding1280-{g}-shots.txt'
        if not journal.exists() or f'PASS connected G{g}-C01-C02' not in journal.read_text():
            errors.append('Incomplete connected day grade '+str(g))
        if journal.exists():
            counts=[line for line in journal.read_text().splitlines() if line.startswith('watch ')]
            if len(counts)!=1: errors.append('Missing collision summary G'+str(g))
            else:
                print('G'+str(g),counts[0])
                (out/f'G{g}-watch.txt').write_text(counts[0]+'\n')
        for shot in ('Reopen','Stamp','DayEnd','Complete','Water','Pour'):
            if not (out/f'G{g}-{shot}1280.png').is_file(): errors.append('Missing '+str(g)+' '+shot)
        second=out/f'Reopen1280-{g}-shots.txt'
        if not second.exists() or 'PASS cold restart' not in second.read_text():
            errors.append('No restart proof G'+str(g))
    frames={}
    for log in out.glob('*-shots.txt'):
        if log.name.startswith('DayMetrics'): continue
        for line in log.read_text().splitlines():
            if line.startswith('match '):
                _,shot,params=line.partition(' frame=')[0].split(' ',2)
                frames[('Before-' if log.name.startswith('Old') else '')+shot]=params
    for key in ('Junior','Hamza','Senior','Omar','Grandma','Grandpa','Vendor','Walker','Neighbour','Sunset'):
        old,new=('EarlierSunset','L-DYNYardSunset') if key=='Sunset' else ('OldFace'+key,'Face'+key)
        if not frames.get(old) or frames.get(old)!=frames.get(new):
            errors.append('Art study lens mismatch '+key)
        if not all((out/(t+'1280.png')).is_file() for t in (old,new)):
            errors.append('Missing pair '+key)
        if key!='Sunset':
            smile=out/('Smile'+key+'1280.png')
            neutral=out/(new+'1280.png')
            if frames.get(new)!=frames.get('Smile'+key) or not smile.exists() or not neutral.exists() or smile.read_bytes()==neutral.read_bytes():
                errors.append('Unmatched expression or unchanged face '+key)
            if key in ('Hamza','Omar','Grandma','Grandpa'):
                samples=set()
                for pose in ('Face','Smile','Surprise','Worry','Speech','Blink'):
                    sample=out/(pose+key+'1280.png')
                    if frames.get(new)!=frames.get(pose+key) or not sample.exists():
                        errors.append('Missing expression or changed lens '+pose+key)
                        continue
                    with Image.open(sample) as portrait:
                        samples.add(portrait.crop((468,263,812,564)).tobytes())
                if len(samples)!=6: errors.append('Duplicate expression '+key)
    approved=Path("docs/ms04-review/batch-04")
    settings={line.split(' ',1)[0]:line.partition(' ')[2].partition(' frame=')[0]
              for line in (approved/'capture-settings.txt').read_text().splitlines()[1:]}
    # The water activity now reframes both furrows above the controls.
    # Match it against the same new lens in the paired control process.
    for shot in ('Order','CoverPlay','Sow','Rows','ArRoute','EnRoute'):
        if settings.get(shot)!=frames.get(shot): errors.append('Approved camera mismatch '+shot)
        shutil.copy(approved/(shot+'1280.png'),out/('Batch4-'+shot+'1280.png'))
    for stem in home_pairs:
        if not frames.get(stem) or frames[stem]!=frames.get('Before-'+stem):
            errors.append('Camera or lighting mismatch '+stem)
        for prefix in ('Before-',''):
            if not (out/(prefix+stem+'1280.png')).exists(): errors.append('Missing '+prefix+stem)
if compare:
    for stem in pairs:
        for prefix in ('Before-',''):
            if not (out/(prefix+stem+'1280.png')).exists(): errors.append('Missing comparison '+prefix+stem)
    for stem in ['Crown','L-DYNHouseSunset']:
        name=stem+'1280.png'
        if (out/name).is_file() and (out/('Before-'+name)).is_file():
            if (out/name).read_bytes()==(out/('Before-'+name)).read_bytes():
                errors.append('Unchanged canopy capture '+name)
for stem in pairs if focused else ('Bench','Grandma','Grandpa','Omar','Lobby','ArTitle','Pupil1','Pupil3','Pupil5','Watered','Staircase','ArBedroom','ArKitchen'):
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
if home_compare and not (out/'APX-Day.csv').exists(): errors.append('Missing APX-Day.csv')
elif home_compare:
    shots={r['shot']:r for r in csv.DictReader((out/'APX-Day.csv').open())}
    for locale in ('ArRoute','EnRoute','ArRouteOpening','EnRouteOpening'):
        if locale in shots and int(shots[locale]['drawCalls'])>120:
            errors.append('Full map over 120 calls '+locale)
    for label in set(shots) | {'DigPlay','CoverPlay','Drain','Order','Sow','WaterMeter','Overflow','Rows','Sown','Rocket','Fava','Leaflets','ArRoute','EnRoute','Fig','SownClose','RocketClose','FavaClose','LeafletsClose','BloomClose','PodsClose','GateSaeed','GateOmar','Drained'}:
        if label not in shots: errors.append('No counters for '+label)
        elif not (0<int(shots[label]['drawCalls'])<=150 and 0<int(shots[label]['triangles'])<=220000):
            errors.append('Outside budget '+label)
print(errors)
sys.exit(int(bool(errors)))
