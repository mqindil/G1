#!/usr/bin/env bash
set -euo pipefail
mkdir -p ArabicCheck/{Assets/Tests,Assets/Resources,ProjectSettings,Packages} rtl-proof
cp GrowingStreetUnity/ProjectSettings/ProjectVersion.txt ArabicCheck/ProjectSettings/
cp ci/rtl/ArabicSmoke.cs ArabicCheck/Assets/Tests/
echo '{"name":"Zar3aArabic","references":["Unity.TextMeshPro","UnityEngine.UI","RTLTMPro"],"optionalUnityReferences":["TestAssemblies"],"autoReferenced":false}' > ArabicCheck/Assets/Tests/Zar3aArabic.asmdef
echo '{"dependencies":{"com.unity.ugui":"2.0.0","com.unity.test-framework":"1.4.6","com.unity.modules.imageconversion":"1.0.0","com.unity.modules.imgui":"1.0.0","com.unity.modules.audio":"1.0.0","com.unity.modules.physics":"1.0.0","com.unity.modules.physics2d":"1.0.0","com.unity.modules.animation":"1.0.0"}}' > ArabicCheck/Packages/manifest.json
src=$(mktemp -d)
rev=f480419bbbffed1be3c129d68cc0182afcfbcac3
git -C "$src" init -q
git -C "$src" fetch -q --depth 1 https://github.com/pnarimani/RTLTMPro.git "$rev"
git -C "$src" checkout -q FETCH_HEAD -- 'Assets/RTLTMPro/Scripts/Runtime' 'Assets/TextMesh Pro/Resources' 'Assets/TextMesh Pro/Shaders'
cp -r "$src/Assets/RTLTMPro/Scripts/Runtime" ArabicCheck/Assets/RTLRuntime
cp -r "$src/Assets/TextMesh Pro" ArabicCheck/Assets/
font=ArabicCheck/Assets/Resources/Kufi.ttf
curl -fsSL --retry 2 'https://raw.githubusercontent.com/google/fonts/d50d12f162efc7bde4ce60f64b03949c56c9f317/ofl/notokufiarabic/NotoKufiArabic%5Bwght%5D.ttf' -o "$font"
test "$(git hash-object "$font")" = 9bb606f2ba004955109ea00a883cc23959b8d8e2
