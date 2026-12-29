from pathlib import Path
from PIL import Image
import os, subprocess, time, sys
folder=Path('player-proof')
folder.mkdir(exist_ok=True)
issues=[]
for scenario in sys.argv[1:]:
    home=Path('profiles',scenario).resolve()
    home.mkdir(parents=True,exist_ok=True)
    log=home/'player.log'
    env=dict(os.environ,HOME=str(home),XDG_CONFIG_HOME=str(home/'.config'),
             LIBGL_ALWAYS_SOFTWARE='1')
    proc=subprocess.Popen(['./player/Street.x86_64','-screen-fullscreen','0',
        '-screen-width','1280','-screen-height','720','-force-glcore','-logFile',str(log),
        '-streetInspect',scenario,'-streetStep','1'],env=env)
    try:
        end=time.monotonic()+95
        while time.monotonic()<end and proc.poll() is None:
            frame=next(home.rglob(scenario+'-*.tga'),None)
            if frame and frame.stat().st_size>18:
                try:
                    with Image.open(frame) as im:
                        im.load()
                        im.save(folder/(scenario+'.png'))
                    break
                except OSError: pass
            time.sleep(.4)
        else: issues.append(scenario+': no frame')
    finally:
        if proc.poll() is None:
            proc.terminate()
            try: proc.wait(timeout=5)
            except subprocess.TimeoutExpired: proc.kill(); proc.wait()
    lines=log.read_text(errors='replace').splitlines() if log.exists() else []
    summary=[l for l in lines if l.strip().startswith(('[Street]','Renderer:','Version:','Vendor:','Initialize engine version:')) and 'Frame /' not in l]
    errors=[l[:250] for l in lines if 'Exception:' in l or 'Shader error' in l or 'Failed to initialize graphics' in l]
    if errors: issues.append(scenario+': '+str(len(errors))+' errors')
    print(scenario,summary,errors[:3],flush=True)
    (folder/(scenario+'.txt')).write_text('\n'.join(summary+errors[:3]))
print(issues)
sys.exit(int(bool(issues)))
