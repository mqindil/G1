"""Package owner-cleared WAV takes by dialogue ID, or verify without FFmpeg."""
import argparse
import csv
import hashlib
import json
from pathlib import Path
import subprocess
import tempfile

resources=Path(__file__).resolve().parents[1]/"Assets/Resources"
root=resources/"Voice"
manifest=root/"lines.json"

def encode(source,out):
    args=["ffmpeg","-v","error","-y","-nostdin"]
    if source is None:
        # A short soft paper sound, never a speaker impression or a shipped line.
        args+=["-f","lavfi","-i","anoisesrc=d=0.18:c=pink:r=24000:a=0.09:seed=41",
               "-af","afade=t=in:d=0.025,afade=t=out:st=0.04:d=0.14"]
    else:
        args+=["-i",str(source)]
    subprocess.run(args+["-map_metadata","-1","-vn","-ac","1","-ar","24000",
                         "-c:a","libvorbis","-q:a","3",str(out)],check=True)

def meta(p):
    guid=hashlib.sha256(p.relative_to(root).as_posix().encode()).hexdigest()[:32]
    return f"""fileFormatVersion: 2
guid: {guid}
AudioImporter:
  externalObjects: {{}}
  serializedVersion: 8
  defaultSettings:
    serializedVersion: 2
    loadType: 1
    sampleRateSetting: 2
    sampleRateOverride: 24000
    compressionFormat: 1
    quality: 0.45
    conversionMode: 0
    preloadAudioData: 1
  platformSettingOverrides: {{}}
  forceToMono: 1
  normalize: 0
  ambisonic: 0
  3D: 0
  userData:
  assetBundleName:
  assetBundleVariant:
"""

def check(p):
    data=p.read_bytes()
    pos=data.find(b'\x01vorbis')
    if not data.startswith(b'OggS') or pos<0 or data[pos+11]!=1 or int.from_bytes(data[pos+12:pos+16],"little")!=24000:
        raise ValueError(f"Expected mono 24 kHz Vorbis in {p.name}")
    if len(data)>192*1024: raise ValueError(f"Split long line {p.name}")

def main():
    parser=argparse.ArgumentParser(description=__doc__)
    group=parser.add_mutually_exclusive_group()
    group.add_argument("--fill-missing",action="store_true")
    group.add_argument("--takes",type=Path,help="private folder containing ar/ID.wav and/or en/ID.wav")
    group.add_argument("--sheet",type=Path)
    group.add_argument("--inbox",action="store_true",help="import cleared WAVs from ArtSource/VoiceInbox")

    args=parser.parse_args()
    if args.inbox: args.takes=Path(__file__).resolve().parent/"VoiceInbox"
    doc=json.loads(manifest.read_text())
    lines=doc["lines"]
    by_id={row["id"]:row for row in lines}
    if len(by_id)!=len(lines) or len({row['key'] for row in lines})!=len(lines):
        raise ValueError("Duplicate dialogue ID or key")
    labels={}
    for lang in ("ar","en"):
        labels[lang]={x["key"]:x["value"] for x in json.loads((resources/"Localization"/(lang+".json")).read_text())["entries"]}
    with tempfile.TemporaryDirectory() as tmp:
        marker=Path(tmp)/"marker.ogg"
        if args.takes:
            takes=[x for x in args.takes.rglob("*") if x.is_file() and not x.name.startswith(".") and x!=args.takes/"README.md"]
            for x in takes:
                if x.suffix!=".wav" or x.parent.parent!=args.takes or x.is_symlink():
                    raise ValueError("Expected ar/ID.wav or en/ID.wav: "+x.name)
            if not takes: raise ValueError("No takes")
            for file in takes:
                if file.stem not in by_id or file.parent.name not in labels: raise ValueError(file.name)
        updates={}
        for lang in labels:
            for lid,line in by_id.items():
                if not labels[lang][line["key"]].strip(): raise ValueError(lid)
                p=root/lang/(lid+".ogg")
                sidecar=p.with_suffix(".ogg.meta")
                wav=args.takes/lang/(lid+".wav") if args.takes else None
                if wav and wav.exists():
                    work=Path(tmp)/(lang+lid+".ogg")
                    encode(wav,work)
                    check(work)
                    updates[p]=work.read_bytes()
                    line[lang]=True
                elif args.fill_missing and not line[lang] and not p.exists():
                    if not marker.exists(): encode(None,marker)
                    check(marker)
                    updates[p]=marker.read_bytes()
                else: check(p)
                if args.fill_missing and not sidecar.exists(): updates[sidecar]=meta(p).encode()
                elif sidecar.read_text()!=meta(p): raise ValueError(sidecar.name)
        for p,data in updates.items(): p.write_bytes(data)
        if args.takes: manifest.write_text(json.dumps(doc,indent=2)+"\n")
    if args.sheet:
        with args.sheet.open("w",encoding="utf-8-sig",newline="") as f:
            writer=csv.writer(f,lineterminator="\n")
            writer.writerow(["Dialogue ID","Arabic (Egypt)","English"])
            for lid,line in by_id.items(): writer.writerow([lid]+[labels[lang][line["key"]] for lang in labels])
    print(len(lines),"dialogue IDs,",len(lines)*2,"mobile clips,",sum(row[lang] for row in lines for lang in labels),"recorded")

if __name__=="__main__": main()
