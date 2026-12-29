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

# URP 17.0.4's standalone Shadows include needs the LerpWhiteTo definition.
shader=Path('GrowingStreetUnity/Assets/Resources/Maadi/Family.shader')
shadows=b'#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"'
material=b'#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/CommonMaterial.hlsl"'
s=shader.read_bytes()
if s.count(shadows)!=1:
    raise SystemExit('Re-audit Family ShadowCaster imports')
if material not in s:
    shader.write_bytes(s.replace(shadows,material+b'\n            '+shadows))
