"""Run with Python 3.9+ on a trusted, activated Unity host. Never import the working copy."""
import argparse, hashlib, os, subprocess, tempfile, zipfile
from pathlib import Path

repo = Path(__file__).resolve().parents[3]
branch = "feature/maadi-restoration"
version = "6000.0.58f2"

def git(*args):
    return subprocess.check_output(["git", *args], cwd=repo, text=True).strip()

def check_apk(path):
    if list(path.parent.glob("*.obb")):
        raise ValueError("Unexpected split APK")
    with zipfile.ZipFile(path) as apk:
        files = set(apk.namelist())
        if not {"AndroidManifest.xml", "classes.dex", "lib/arm64-v8a/libunity.so",
                "lib/arm64-v8a/libil2cpp.so"}.issubset(files) or apk.testzip():
            raise ValueError("Missing or damaged Android player")

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("editor", type=Path, help="Unity executable, not Hub")
    parser.add_argument("--check", action="store_true", help="Check export only, no Editor launch")
    parser.add_argument("--web", action="store_true", help="Package a traceable WebGL export")
    args = parser.parse_args()
    revision = git("rev-parse", "HEAD")
    if git("branch", "--show-current") != branch or git("rev-parse", "origin/"+branch) != revision:
        raise SystemExit("Fetch origin and check out the reviewed development branch tip")
    if git("status", "--porcelain"):
        raise SystemExit("Use a clean clone. Local changes will not be built.")
    with tempfile.TemporaryDirectory(prefix="street-") as d:
        folder = Path(d)
        archive = folder/"source.zip"
        git("archive", "--format=zip", "-o", str(archive), revision, "GrowingStreetUnity")
        with zipfile.ZipFile(archive) as source:
            source.extractall(folder)
        project = folder/"GrowingStreetUnity"
        if (project/"ProjectSettings/ProjectVersion.txt").read_text().splitlines()[0] != "m_EditorVersion: "+version:
            raise SystemExit("Check editor version before proceeding")
        if not (project/"Assets/Scenes/Courtyard.unity").is_file():
            raise SystemExit("Missing Courtyard scene")
        (project/".street-export").write_text(revision)
        if args.check:
            print("Export OK", revision, version)
            return
        editor = args.editor.resolve(strict=True)
        out = repo/"GrowingStreetUnity/Builds"/revision[:12]
        out.mkdir(parents=True, exist_ok=True)
        if args.web:
            import WebReceipt
            web = folder/("web."+revision[:12])
            run = Path(tempfile.mkdtemp(prefix="web-",dir=out))
            subprocess.run([str(editor), "-batchmode", "-quit", "-projectPath", str(project),
                            "-buildTarget", "WebGL", "-executeMethod", "StreetEditor.BuildWeb",
                            "-logFile", str(run/"Editor.log")], check=True,
                           env=dict(os.environ, STREET_REVISION=revision, STREET_WEB=str(web)))
            package = run/(web.name+".zip")
            WebReceipt.package(web, package, branch, revision, version)
            print("Private WebGL package", package)
            return
        apk = folder/("GrowingStreet-Test-"+revision[:12]+".apk")
        log = out/"Editor.log"
        print("Building", revision, "log", log, flush=True)
        subprocess.run([str(editor), "-batchmode", "-quit", "-projectPath", str(project),
                        "-buildTarget", "Android", "-executeMethod", "StreetEditor.BuildPhone",
                        "-logFile", str(log)], check=True,
                       env=dict(os.environ, STREET_REVISION=revision, STREET_APK=str(apk)))
        check_apk(apk)
        receipt=Path(str(apk)+".receipt")
        lines=receipt.read_text(encoding="utf-8-sig").splitlines()
        if len(lines)<3 or lines[0]!=revision or not lines[1].endswith("."+revision[:12]) or lines[2]!="Assets/Scenes/Courtyard.unity":
            raise ValueError("Missing or mismatched build receipt")
        import shutil
        shutil.copyfile(receipt, out/receipt.name)
        print("Version",lines[1],"commit",revision)
        digest = hashlib.sha256()
        with apk.open("rb") as src:
            for chunk in iter(lambda: src.read(1048576), b""):
                digest.update(chunk)
        shutil.copyfile(apk, out/apk.name)
        (out/(apk.name+".sha256")).write_text(digest.hexdigest()+"  "+apk.name+"\n")
        print("Private test package", out/apk.name, digest.hexdigest())

if __name__ == "__main__":
    main()
