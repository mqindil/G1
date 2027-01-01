#!/usr/bin/env bash
# Compare the verified signer's public fingerprint to the installed MS-03 build.
set -euo pipefail
apk=${1:?Expected one Unity development APK}
expected=1bc279900388a65b5611a9ce6d699a6d65c59b2a2e03d802929c8466442f06d0
package=com.mqindil.ourgrowingstreet.diagnostics
checker=$(find "$ANDROID_HOME/build-tools" -name apksigner | sort -V | tail -1)
test -x "$checker"
echo "Verifying Android signature"
"$checker" verify --verbose --print-certs "$apk" > "$RUNNER_TEMP/apksigner.txt"
cat "$RUNNER_TEMP/apksigner.txt"
echo "Reading application identifier"
"${checker%/*}/aapt" dump badging "$apk" > "$RUNNER_TEMP/badging.txt"
grep -m1 '^package:' "$RUNNER_TEMP/badging.txt"
grep -q "^package: name='$package'" "$RUNNER_TEMP/badging.txt" || { echo "::error::Unexpected Android application ID"; exit 1; }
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
# Unity signs these debug builds with an embedded v1 certificate.
# Avoid dependency on a particular apksigner version's English labels.
unzip -p "$apk" META-INF/CERT.RSA > "$RUNNER_TEMP/signer.p7b"
openssl pkcs7 -inform DER -in "$RUNNER_TEMP/signer.p7b" -print_certs -out "$RUNNER_TEMP/signer.pem"
cert=$(openssl x509 -in "$RUNNER_TEMP/signer.pem" -noout -fingerprint -sha256 | cut -d= -f2 | tr -d ':' | tr A-F a-f)
[[ "$cert" =~ ^[0-9a-f]{64}$ ]]
echo "Verified certificate SHA-256 $cert"
if [[ "$cert" == "$expected" ]]; then
  echo 'scope=matching-signer' >> "$GITHUB_OUTPUT"
  echo 'MS-03 signing certificate matched. Keep all existing game data.' > verified-apk/INSTALL.txt
else
  echo "::warning::Different diagnostic signer. Use a separate device only. Preserve the existing app and data."
  echo 'scope=separate-device-only' >> "$GITHUB_OUTPUT"
  echo 'Different signature. For a separate device only. Never uninstall the existing game to install this APK.' > verified-apk/INSTALL.txt
fi
echo "$cert" >> verified-apk/INSTALL.txt
