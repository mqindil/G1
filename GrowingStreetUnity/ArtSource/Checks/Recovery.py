"""Run before the first Unity import or from a clean checkout. Standard library only."""
from pathlib import Path
import gzip
import json
import re
import subprocess

project = Path(__file__).resolve().parents[2]
repo = project.parent

def require(ok, message):
    if not ok:
        raise SystemExit(str(message))

def tracked():
    data = subprocess.check_output(['git', 'ls-files', '-z'], cwd=repo).decode()
    return {repo / item for item in data.split('\0') if item}

files = tracked()
for f in files:
    require(f.is_file(), f'Missing in checkout {f}')
    require(f.suffix.lower() not in {'.key', '.p12', '.keystore', '.pem', '.jks', '.pfx'}, f'Private material {f}')
    with f.open('rb') as source:
        require(not source.read(80).startswith(b'version https://git-lfs.github.com/spec/'), f'Run git lfs pull for {f}')

docs = 'AGENTS MASTER_PROMPT PROJECT_STATE ROADMAP GAME_DESIGN ARCHITECTURE DECISIONS KNOWN_ISSUES BUILD_GUIDE HANDOVER CHANGELOG TEST_REPORT PROJECT_STATUS NEXT_STEPS'.split()
for name in docs:
    f = repo / (name + '.md')
    require(f in files and f.stat().st_size > 150, f'Incomplete handover {name}')
    for target in re.findall(r'\]\(([^)#]+)\)', f.read_text()):
        if '://' not in target:
            require((repo / target).resolve() in files, f'Broken link in {name} to {target}')

assets = project / 'Assets'
guids = {}
targets = set()
for f in files:
    if assets not in f.parents:
        continue
    if f.suffix == '.meta':
        asset = f.with_suffix('')
        require(asset.is_dir() or asset in files, f'Orphan {f}')
        match = re.search(r'^guid: ([0-9a-f]{32})$', f.read_text(), re.M)
        require(match, f'No GUID in {f}')
        key = match[1]
        require(key not in guids, f'Duplicate GUID {key} in {f} and {guids.get(key)}')
        guids[key] = asset
    else:
        require(f.stat().st_size > 0, f'Empty asset {f}')
        targets.add(f)
        targets.update(parent for parent in f.parents if assets in parent.parents)
for item in targets:
    require(Path(str(item)+'.meta') in files, f'Missing metadata {item}')

settings = project / 'ProjectSettings'
scene = (settings/'EditorBuildSettings.asset').read_text()
scene_guid = re.search(r'path: Assets/Scenes/Courtyard.unity\s+guid: (\w+)',scene)
require(scene_guid and guids.get(scene_guid[1]) == assets/'Scenes/Courtyard.unity', 'Courtyard scene mismatch')
require('6000.' in (settings/'ProjectVersion.txt').read_text(), 'Unexpected editor major')
manifest = json.loads((project/'Packages/manifest.json').read_text())
require(manifest['dependencies']['com.unity.render-pipelines.universal']=='17.0.4','Review URP changes')
resources = assets/'Resources'
keys = {p.relative_to(resources).with_suffix('').as_posix() for p in files if resources in p.parents and p.suffix != '.meta'}
for script in (assets/'Scripts').glob('*.cs'):
    for key in re.findall(r'Resources.Load<[^>]+>\("([^"]+)"\)',script.read_text()):
        if key != 'Art/CourtyardLit':
            require(key in keys, f'{script.name} missing {key}')
for name in 'Hamza Omar Grandma Grandpa Vendor Walker Boulevard'.split():
    payload = gzip.decompress((resources/'Maadi'/(name+'.bytes')).read_bytes())
    require(payload[:4] == (b'MAD1' if name=='Boulevard' else b'OGS1'), name+' header')
require((resources/'Maadi/Weather.bytes').stat().st_size == 256**2*4, 'Weather data size')
print(f'Recovery passed for {len(files)} tracked files, {len(docs)} records, {len(guids)} unique GUIDs and {len(keys)} Resources paths')
