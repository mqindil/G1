"""Package one clean Unity Web export. Check a ZIP or compare it with the live directory."""
import argparse
import datetime
import hashlib
import json
from pathlib import Path
import re
from urllib.parse import quote, urlsplit
from urllib.request import urlopen
import zipfile

scene = "Assets/Scenes/Courtyard.unity"
manifest = "street-build.json"

def digest(stream):
    h = hashlib.sha256()
    for block in iter(lambda: stream.read(262144), b""):
        h.update(block)
    return h.hexdigest()

def package(folder, destination, branch, revision, version):
    receipt = Path(str(folder)+".receipt").read_text(encoding="utf-8-sig").splitlines()
    label = "web."+revision[:12]
    if receipt[:3] != [revision, label, scene] or len(receipt) < 4:
        raise ValueError("Wrong export identity or missing asset evidence")
    files = {}
    for path in sorted(folder.rglob("*")):
        if path.is_file():
            with path.open("rb") as src:
                files[path.relative_to(folder).as_posix()] = digest(src)
    record = dict(branch=branch, revision=revision, unity=version, target="WebGL",
                  utc=datetime.datetime.now(datetime.timezone.utc).isoformat(),
                  version=label, scene=scene, resources=receipt[3:], files=files)
    with zipfile.ZipFile(destination, "x", zipfile.ZIP_DEFLATED) as out:
        for name in files:
            out.write(folder/name, name)
        out.writestr(manifest, json.dumps(record, indent=2))
    verify(destination, revision)

def verify(path, revision, url=None):
    if not re.fullmatch("[0-9a-f]{40}", revision):
        raise ValueError("Expected full revision")
    with zipfile.ZipFile(path) as archive:
        names = archive.namelist()
        record = json.loads(archive.read(manifest))
        files = record["files"]
        if (record["revision"] != revision or record["version"] != "web."+revision[:12]
                or record["scene"] != scene or record["target"] != "WebGL"
                or record["branch"] != "feature/maadi-restoration" or record["unity"] != "6000.0.58f2"
                or not record["resources"] or len(set(names)) != len(names)
                or set(names) != set(files) | {manifest}):
            raise ValueError("Unexpected player, revision, duplicate or unlisted file")
        index = archive.read("index.html").decode("utf-8-sig")
        for ext in (".loader.js", ".framework.js", ".data", ".wasm"):
            group = [n for n in names if n.startswith("Build/") and n.endswith(ext)]
            if len(group)!=1 or group[0] != "Build/"+record["version"]+ext or group[0][6:] not in index:
                raise ValueError("Stale or missing index binding for "+ext)
        if url and (urlsplit(url).scheme!="https" or "?" in url or "#" in url):
            raise ValueError("Use the HTTPS deployment directory")
        for name in names:
            if any(p in ("", ".", "..") for p in name.split("/")) or "\\" in name:
                raise ValueError("Unexpected path")
            with archive.open(name) as src:
                checksum = digest(src)
            if name != manifest and checksum != files[name]:
                raise ValueError("ZIP mismatch "+name)
            if url:
                with urlopen(url.rstrip("/")+"/"+quote(name),timeout=60) as src:
                    if digest(src)!=checksum:
                        raise ValueError("Hosted file mismatch "+name)
    with open(path,"rb") as src:
        print("Hosted bytes match" if url else "Archive verified", revision, "SHA256", digest(src))

if __name__=="__main__":
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument("archive")
    parser.add_argument("revision")
    parser.add_argument("--url")
    args=parser.parse_args()
    verify(args.archive,args.revision,args.url)
