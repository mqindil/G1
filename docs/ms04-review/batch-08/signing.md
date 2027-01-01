# MS-04 · Android preflight

**On hold.** No additional Android build was authorized or run. The [existing phone workflow](../../../.github/workflows/zar3a-ms04-phone.yml) still has the old check. Leave it untouched until explicit owner authorization. The [inactive template](../../../ci/android/zar3a-ms04-phone.yml) calls the [revised verifier](../../../ci/android/inspect-apk.sh) and preserves the package after the package and scene checks, even if compatibility inspection requires review. No key material is included.

## Previous failure

[Run 53169166297, Android job 164647084455](https://github.com/mqindil/G1/actions/runs/53169166297/job/164647084455) built the package. The exact failure line in the downloaded job log was

```text
2027-01-01T17:14:02.7360161Z ##[error]Process completed with exit code 1.
```

The shell echoed its script before running it. It did not trace the failing command. The last diagnostic before the exit was a Java restricted-method warning. No certificate or Python traceback was printed. A possible exit point was the nonempty check after a version-specific match. The old commands were

```sh
cert=$("$checker" verify --print-certs verified-apk/*.apk | awk '/Signer #1 certificate SHA-256 digest:/ {print tolower($NF)}')
test -n "$cert"
```

The evidence does not identify a specific failed assertion or prove a signing mismatch. No artifact survived that run.

## Read-only Linux test

[Run 53179071794](https://github.com/mqindil/G1/actions/runs/53179071794) tested [f449da59](https://github.com/mqindil/G1/commit/f449da59686ca47410051c56a70185f343358c2c) against the existing MS-03 artifact from [run 52918361729](https://github.com/mqindil/G1/actions/runs/52918361729). The [test script](../../../ci/android/test-inspection.sh) checks the original file hash, signature and package. The archived APK predates the provider. Only that hash-pinned sample may skip the new provider check.

The alternate filename fixtures use the public MS-03 certificate with three archive entry suffixes. The no-v1 case uses a text fixture for verified signer output. The mismatch warning below is deliberately exercised by a test value. These are parser and classification tests. They do not establish compatibility with a future APK.

```text
Verifying Android signature
Verified certificate SHA-256 1bc279900388a65b5611a9ce6d699a6d65c59b2a2e03d802929c8466442f06d0
package: name='com.mqindil.ourgrowingstreet.diagnostics' versionCode='220863123' versionName='220863123.2083aa95dc26' platformBuildVersionName='16' platformBuildVersionCode='36' compileSdkVersion='36' compileSdkVersionCodename='16'
PASS MS-03 signature and application ID (sample only, no provider check)
PASS META-INF/CERT.RSA 1bc279900388a65b5611a9ce6d699a6d65c59b2a2e03d802929c8466442f06d0
PASS alternate filename .RSA
PASS alternate filename .DSA
PASS alternate filename .EC
PASS no META-INF signer, verified certificate output
PASS missing and ambiguous signer results require inspection
##[warning]Different diagnostic signer. Use a separate device only. Preserve the existing app and data.
PASS different signer exits 0 with separate-device-only warning
```

The verifier checks the Android signature first. It reads the verified certificate digest, supports alternate v1 filenames when v1 verifies, and accepts certificate output without a v1 entry. A missing or ambiguous result requires review. A different valid signer retains the artifact with a **separate device only** warning. The installed game and its data must be kept.

If the owner approves exactly one free rebuild, replace the old workflow with the inactive template in that authorized build commit. Keep automatic debug signing. Inspect its receipt, manifest, provider, signature and checksum before any installation advice.
