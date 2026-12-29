import hashlib, sys, shutil
from pathlib import Path
sys.path.insert(0, 'GrowingStreetUnity/ArtSource/Checks')
from BuildPhone import check_apk
revision=sys.argv[1]
apk=Path('phone',f'Zar3a-{revision[:12]}.apk')
check_apk(apk)
receipt=apk.with_suffix('.apk.receipt').read_text(encoding='utf-8-sig').splitlines()
if receipt[0]!=revision or not receipt[1].endswith('.'+revision[:12]) or receipt[2]!='Assets/Scenes/Courtyard.unity':
    raise ValueError('Mismatched revision or scene')
digest=hashlib.sha256(apk.read_bytes()).hexdigest()
print(apk.name, apk.stat().st_size, digest)
# Unity may own phone/ as root. Read from it and publish to a runner-owned directory.
out=Path('verified-apk')/apk.name
shutil.copyfile(apk,out)
shutil.copyfile(apk.with_suffix('.apk.receipt'),out.with_suffix('.apk.receipt'))
if hashlib.sha256(out.read_bytes()).hexdigest()!=digest:
    raise ValueError('APK copy failed integrity verification')
out.with_suffix('.apk.sha256').write_text(digest+'  '+apk.name+'\n')
