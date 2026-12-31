from pathlib import Path
from PIL import Image
import os, subprocess, time, sys
folder=Path('player-proof')
folder.mkdir(exist_ok=True)
issues=[]
for scenario in sys.argv[1:]:
    home=Path('profiles',scenario).resolve()
    home.mkdir(parents=True,exist_ok=True)
    profile,step=('FirstProfile','2') if scenario=='ArabicProfile' else (scenario,'1')
    log=home/'player.log'
    (home/'.asoundrc').write_text('pcm.!default { type pulse }\nctl.!default { type pulse }\n')
    env=dict(os.environ,HOME=str(home),XDG_CONFIG_HOME=str(home/'.config'),
             CAPTURE_DIR=str(home),LIBGL_ALWAYS_SOFTWARE='1', SDL_AUDIODRIVER='dummy')
    proc=subprocess.Popen(['./player/Street.x86_64','-screen-fullscreen','0',
        '-screen-width','1280','-screen-height','720','-force-glcore','-logFile',str(log),
        '-streetInspect',profile,'-streetStep',step],env=env)
    try:
        end=time.monotonic()+65
        while time.monotonic()<end and proc.poll() is None:
            if (home/(profile+'.png')).is_file():
                break
            frame=next(home.rglob(profile+'-*.tga'),None)
            if frame and frame.stat().st_size>18:
                try:
                    with Image.open(frame) as im:
                        im.load()
                        im.save(folder/(scenario+'.png'))
                    break
                except OSError: pass
            time.sleep(.4)
        if not (home/(profile+'.png')).exists() and not (folder/(scenario+'.png')).exists():
            issues.append(scenario+': no frame')
            subprocess.run(['xwd','-root','-silent','-out',str(home/'display.xwd')],timeout=8)
            subprocess.run(['convert',str(home/'display.xwd'),str(folder/(scenario+'-diagnostic.png'))],check=False)
    finally:
        if proc.poll() is None:
            proc.terminate()
            try: proc.wait(timeout=5)
            except subprocess.TimeoutExpired: proc.kill(); proc.wait()
    if (home/(profile+'.png')).is_file():
        with Image.open(home/(profile+'.png')) as im: im.save(folder/(scenario+'.png'))
    lines=log.read_text(errors='replace').splitlines() if log.exists() else []
    summary=[l for l in lines if l.strip().startswith(('[MS01]','[Street]','Renderer:','Version:','Vendor:','Initialize engine version:')) and 'Frame /' not in l]
    errors=[l[:250] for l in lines if 'FMOD failed' in l or 'Exception:' in l or 'Shader error' in l or 'Failed to initialize graphics' in l]
    if errors: issues.append(scenario+': '+str(len(errors))+' errors')
    print(scenario,summary,errors[:3],flush=True)
    (folder/(scenario+'.txt')).write_text('\n'.join(summary+errors[:3]))
    if not (folder/(scenario+'.png')).exists():
        print([line[:180] for line in lines[-25:] if not any(s in line.lower() for s in ['id:', 'token', 'email','password','license','http'])])
        break
print(issues)
sys.exit(int(bool(issues)))
