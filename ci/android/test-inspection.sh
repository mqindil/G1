#!/usr/bin/env bash
# Run with the original, immutable MS-03 build. No project, emulator or keys required.
set -euo pipefail
source "$(dirname "$0")/inspect-apk.sh"
sample=$(realpath "${1:?Path to MS-03 APK}")
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT
cd "$work"
echo "3ca700129c0acf3fcd2fa811a43a4c35a38fb6b26ab688741e9004f793ec58c1  $sample" | sha256sum --check
if [[ "${2:-}" != "--fixtures-only" ]]; then inspect "$sample" --sample-ms03; fi

# Exercise extraction paths independently of installed build tools. These
# small ZIP fixtures contain only public metadata. They are not APKs.
python3 - "$sample" <<'PY'
import sys,zipfile
with zipfile.ZipFile(sys.argv[1]) as src:
    for suffix in ('RSA','DSA','EC','none'):
        with zipfile.ZipFile(suffix+'.zip','w') as fixture:
            if suffix!='none':
                fixture.writestr('META-INF/OTHER.'+suffix,src.read('META-INF/CERT.RSA'))
PY
echo 'Verified using v1 scheme (JAR signing): true' > v1.txt
[[ $(fingerprint "$sample" v1.txt) == "$expected" ]]
echo "PASS META-INF/CERT.RSA $expected"
for ext in RSA DSA EC; do
  [[ $(fingerprint "$ext.zip" v1.txt) == "$expected" ]]
  echo "PASS alternate filename .$ext"
done
printf 'Signer (minSdkVersion=24) certificate SHA-256 digest: %s\n' "$expected" > v2.txt
[[ $(fingerprint none.zip v2.txt) == "$expected" ]]
echo 'PASS no META-INF signer, verified certificate output'
echo "Signer #2 certificate SHA-256 digest: $(printf '%064d' 1)" >> v2.txt
if fingerprint none.zip v2.txt 2>/dev/null; then exit 1; fi
if fingerprint none.zip /dev/null 2>/dev/null; then exit 1; fi
echo 'PASS missing and ambiguous signer results require inspection'
export GITHUB_OUTPUT="$work/classification"
mkdir verified-apk
classify "$expected"
grep -qx 'scope=matching-signer' "$GITHUB_OUTPUT"
classify "$(printf '%064d' 2)"
grep -qx 'scope=separate-device-only' "$GITHUB_OUTPUT"
grep -q 'Never uninstall' verified-apk/INSTALL.txt
echo 'PASS different signer exits 0 with separate-device-only warning'
