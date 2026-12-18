"""Synthetic archives only, no player or deployment."""
from pathlib import Path
import tempfile
from unittest.mock import patch
import WebReceipt as web

revision = "a"*40
label = "web."+revision[:12]
with tempfile.TemporaryDirectory() as root:
    folder = Path(root)/label
    build = folder/"Build"
    build.mkdir(parents=True)
    Path(str(folder)+".receipt").write_text("\n".join([revision,label,web.scene,"fixture"]))
    for suffix in (".loader.js",".framework.js",".wasm",".data"):
        (build/(label+suffix)).write_bytes(b"fixture")
    (folder/"index.html").write_text(" ".join(p.name for p in build.iterdir()))
    def pack(name):
        web.package(folder, Path(root)/name, "feature/maadi-restoration", revision, "6000.0.58f2")
    def reject(action):
        try:
            action()
        except ValueError:
            return
        raise AssertionError("accepted invalid fixture")
    pack("valid.zip")
    def compare():
        with patch.object(web, "urlopen", lambda url, timeout: (folder/url.split("example.org/")[1]).open("rb")):
            web.verify(Path(root)/"valid.zip",revision,"https://example.org/")
    with web.zipfile.ZipFile(Path(root)/"valid.zip") as z:
        z.extract(web.manifest,folder)
    compare()
    (build/(label+".data")).write_bytes(b"mixed")
    reject(compare)
    (folder/web.manifest).unlink()
    reject(lambda:web.verify(Path(root)/"valid.zip","b"*40))
    (build/"stale.wasm").write_bytes(b"old")
    reject(lambda:pack("duplicate.zip"))
    (build/"stale.wasm").unlink()
    (folder/"index.html").write_text("old")
    reject(lambda:pack("old.zip"))
    print("Web receipt fixtures passed, including four rejection paths")
