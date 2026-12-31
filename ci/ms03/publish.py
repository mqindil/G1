"""Publish only matched release frames and the validated APX table for PR 3."""
import csv
import os
from pathlib import Path
import re
import shutil
import struct
import zlib

source=Path("incoming")
report=Path("docs/ms03-review")
out=report/"engine"
out.mkdir(parents=True,exist_ok=True)
run=os.environ['GITHUB_RUN_ID']
revision=os.environ['GITHUB_SHA']
assert run.isdecimal() and re.fullmatch('[0-9a-f]{40}',revision)
views=[
    ('Sunset house','L-DYNHouseSunset'),('Morning courtyard','L-DYNYardMorning'),
    ('Lobby','Lobby'),('Under the ficus','Crown'),('Hamza, grades 1–2','Pupil1'),
    ('Hamza, grades 3–4','Pupil3'),('Hamza, grades 5–6','Pupil5'),
    ('Omar','Omar'),('Teta','Grandma'),('Gedo','Grandpa')]
def copy_png(name):
    path=source/name
    assert path.is_file() and not path.is_symlink() and path.stat().st_size<6000000
    data=path.read_bytes()
    assert data[:8]==b'\x89PNG\r\n\x1a\n' and data[12:16]==b'IHDR'
    assert struct.unpack_from('>II',data,16)==(1280,720)
    i=8
    while i<len(data):
        n=struct.unpack_from('>I',data,i)[0]
        piece=data[i+4:i+8+n]
        assert zlib.crc32(piece)==struct.unpack_from('>I',data,i+8+n)[0]
        i+=n+12
        if piece[:4]==b'IEND': break
    assert i==len(data) and piece[:4]==b'IEND'
    shutil.copyfile(path,out/name)

lines=['# MS-03 · Unity comparison','',
    f'[Capture run {run}](https://github.com/mqindil/G1/actions/runs/{run}) · [Source](https://github.com/mqindil/G1/commit/{revision}) · [Counters](APX.csv)','',
    'The Linux release player rendered both columns with the same camera fixtures. The left column uses the tree mesh factory, shader and texture from `475856f`. The right uses the revised canopy. The counters come from a separate development player at the same resolution of 1280 × 720. The owner’s phone test is pending.','',
    '| Lighting | Draw calls | Triangles |','| --- | --- | --- |']
with (source/'APX.csv').open() as f:
    rows=list(csv.DictReader(f))
assert len(rows)==36
for mode in ('L-DYN','L-BAKE','L-MIX','All'):
    group=[r for r in rows if mode=='All' or r['variant']==mode]
    assert len(group)==(36 if mode=='All' else 12)
    assert {(r['preset'],r['view']) for r in group}=={(p,v) for p in ('Morning','Midday','Afternoon','Sunset') for v in '012'}
    calls=[int(r['drawCalls']) for r in group]
    tris=[int(r['triangles']) for r in group]
    assert 0<min(calls)<=max(calls)<=150 and 0<min(tris)<=max(tris)<=220000
    lines.append(f'| {mode} | {min(calls)}–{max(calls)} | {min(tris):,}–{max(tris):,} |')
with (out/'APX.csv').open('w',newline='') as f:
    writer=csv.writer(f,lineterminator='\n')
    writer.writerow(['variant','preset','view','drawCalls','triangles'])
    for row in rows:
        writer.writerow([row['variant'],row['preset'],row['view'],int(row['drawCalls']),int(row['triangles'])])
lines+=['','| View | Before | After |','| --- | --- | --- |']
for label,stem in views:
    image=stem+'1280.png'
    copy_png('Before-'+image)
    copy_png(image)
    lines.append(f'| {label} | ![Before {label}](Before-{image}) | ![After {label}]({image}) |')
(out/'README.md').write_text('\n'.join(lines)+'\n')
print('\n'.join(lines[:12]))
