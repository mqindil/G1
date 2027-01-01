#!/usr/bin/env bash
# Inspect an already built APK. Never change the package, signer or phone data.
set -euo pipefail
export LC_ALL=C
expected=1bc279900388a65b5611a9ce6d699a6d65c59b2a2e03d802929c8466442f06d0
package=com.mqindil.ourgrowingstreet.diagnostics

# Prefer the signing certificate in the verified scheme. New build tools
# may prefix the signer with its SDK range. Ignore public-key and source stamps.
fingerprint() {
  local apk=$1 report=$2
  python3 - "$apk" "$report" <<'PY'
from pathlib import Path
import hashlib, re, subprocess, sys, zipfile

def embedded(archive, member):
    try:
        pem=subprocess.run(['openssl','pkcs7','-inform','DER','-print_certs'],
                           input=archive.read(member),capture_output=True,check=True).stdout
        if pem.count(b'BEGIN CERTIFICATE')!=1:
            return None
        der=subprocess.run(['openssl','x509','-outform','DER'],input=pem,
                           capture_output=True,check=True).stdout
        return hashlib.sha256(der).hexdigest()
    except subprocess.CalledProcessError:
        return None

results=set()
for line in Path(sys.argv[2]).read_text(errors='replace').splitlines():
    if 'stamp' in line.lower() or 'public key' in line.lower():
        continue
    m=re.search(r'certificate(?:\s+#\d+)?\s+SHA-?256\s+(?:digest|fingerprint)\s*[:=]\s*([a-f0-9: ]+)$',line,re.I)
    if m:
        digest=re.sub('[: ]','',m[1]).lower()
        if len(digest)==64:
            results.add(digest)
if len(results)>1:
    sys.exit("Multiple verified signers. Review required.")
with zipfile.ZipFile(sys.argv[1]) as z:
    names=[n for n in z.namelist() if re.fullmatch(r'META-INF/[^/]+\.(RSA|DSA|EC)',n,re.I)]
    names.sort(key=lambda n:n.upper()!='META-INF/CERT.RSA')
    v1={f for name in names if (f:=embedded(z,name))}
if results:
    print(results.pop())
elif len(v1)==1 and re.search(r'Verified using v1 scheme.*:\s*true',Path(sys.argv[2]).read_text(),re.I):
    print(v1.pop())
else:
    sys.exit('No unambiguous certificate from verified schemes. Keep the artifact for review.')
PY
}

inspect() {
  local apk=${1:?Expected one development APK} mode=${2:-current}
  local checker cert temp
  temp=$(mktemp -d "${RUNNER_TEMP:-/tmp}/zar3a.XXXXXX")
  checker=$(find "$ANDROID_HOME/build-tools" -name apksigner | sort -V | tail -1)
  test -x "$checker" || { echo "::error::Android build tools unavailable"; return 1; }
  echo "Verifying Android signature"
  "$checker" verify --verbose --print-certs "$apk" > "$temp/signers.txt"
  cert=$(fingerprint "$apk" "$temp/signers.txt")
  echo "Verified certificate SHA-256 $cert"
  "${checker%/*}/aapt" dump badging "$apk" > "$temp/badging.txt"
  grep -m1 '^package:' "$temp/badging.txt"
  grep -q "^package: name='$package'" "$temp/badging.txt" || { echo "::error::Unexpected Android application ID"; return 1; }
  if [[ "$mode" == "--sample-ms03" ]]; then
    # MS-03 predates the new report provider. Only the archived sample may use this mode.
    echo "3ca700129c0acf3fcd2fa811a43a4c35a38fb6b26ab688741e9004f793ec58c1  $apk" | sha256sum --check
    [[ "$cert" == "$expected" ]] || { echo "Unexpected sample signer"; return 1; }
    echo 'PASS MS-03 signature and application ID (sample only, no provider check)'
    return 0
  fi
  echo "Checking report provider and manifest"
  python3 - "$apk" <<'PY'
import sys,zipfile
with zipfile.ZipFile(sys.argv[1]) as pkg:
    if not any(b'Lcom/mqindil/reports/ReportProvider;' in pkg.read(x) for x in pkg.namelist() if x.endswith('.dex')):
        sys.exit("Missing report provider class")
    authority='com.mqindil.ourgrowingstreet.diagnostics.report'
    if not any(authority.encode(fmt) in pkg.read('AndroidManifest.xml') for fmt in ['utf-16le','utf-8']):
        sys.exit("Missing report authority")
PY
  classify "$cert"
}

classify() {
  local cert=$1
  [[ "$cert" =~ ^[0-9a-f]{64}$ ]] || return 1
  if [[ "$cert" == "$expected" ]]; then
    echo 'scope=matching-signer' >> "$GITHUB_OUTPUT"
    echo 'MS-03 signing certificate matched. Keep all existing game data.' > verified-apk/INSTALL.txt
  else
    echo "::warning::Different diagnostic signer. Use a separate device only. Preserve the existing app and data."
    echo 'scope=separate-device-only' >> "$GITHUB_OUTPUT"
    echo 'Different signature. For a separate device only. Never uninstall the existing game to install this APK.' > verified-apk/INSTALL.txt
  fi
  echo "$cert" >> verified-apk/INSTALL.txt
}

if [[ "${BASH_SOURCE[0]}" == "$0" ]]; then inspect "$@"; fi
