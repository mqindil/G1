"""Apply a single candidate guard only in the disposable PlayMode checkout.

Unity Editor can supply a missing-component placeholder that passes a C#
type pattern but throws on .enabled. No new collider, scene or layout edits.
Keep the production source untouched until the owner approves a runtime fix.
"""
from pathlib import Path
src=Path('GrowingStreetUnity/Assets/Scripts/CourtyardArt.cs')
before=b'filter.GetComponent<Collider>() is Collider solid && solid.enabled'
after=b'filter.TryGetComponent<Collider>(out var solid) && solid && solid.enabled'
data=src.read_bytes()
if data.count(before)==1:
    src.write_bytes(data.replace(before,after))
elif data.count(after)!=1:
    raise SystemExit('Re-audit the BakeBlocks guard before continuing')
