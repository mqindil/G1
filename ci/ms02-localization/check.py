"""Check every possible profile and dashboard key, including restored progress."""
import json
import re
from pathlib import Path

assets = Path(__file__).resolve().parents[2] / "GrowingStreetUnity/Assets"
ui = assets / "Resources/Localization"
scripts = assets / "Scripts"

def load(language):
    entries = json.loads((ui / (language + ".json")).read_text(encoding="utf-8"))["entries"]
    table = {}
    for row in entries:
        key, value = row["key"], row["value"]
        if key in table or not value.strip():
            raise ValueError(f"Duplicate or empty {language} entry {key}")
        if language == "ar" and re.search("[a-zA-Z]", value):
            raise ValueError("English text in Arabic caption " + key)
        if language == "en" and re.search("[\u0600-\u06ff]", value):
            raise ValueError("Arabic text in English caption " + key)
        table[key] = value
    return table

def section(name, start, stop):
    code = (scripts / (name + ".cs")).read_text(encoding="utf-8")
    return code.split(start, 1)[1].split(stop, 1)[0]

en, ar = load("en"), load("ar")
if en.keys() != ar.keys():
    raise ValueError("Language key mismatch " + str(en.keys() ^ ar.keys()))
needed = set()
for file, start, stop in [
    ("MaadiLobby", "string[] Uses =", "};"),
    ("MaadiLobby", "static string EquipmentName(", "void DrawKit("),
    ("StoryArabic", "string[] LevelNames=", "};"),
    ("StoryHud", "string[] Goals=", "};"),
    ("StreetDecisions", "string[] WaterGoals=", "};"),
    ("WasteJourney", "string[] Destinations=", "};"),
    ("WasteJourney", "string[] Options=", "};"),
    ("StreetDecisions", "string[] Healthy=", "};"),
    ("StreetDecisions", "string[] Risks=", "};"),
    ("RecoveryYard", "string[] Materials=", "};"),
    ("MaadiLobby", "string[] PageNames =", "};"),
    ("LessonSequence", "public string Prompt=>", "_=>null"),
    ("MaadiLobby", "void LobbyContent(", "void DrawLobby("),
]:
    values = re.findall(r'"([^"]+)"', section(file, start, stop))
    needed.update(v for v in values if "@" not in v and not v.startswith("/"))
    needed.update(re.findall(r"@([^=]+)=", " ".join(values)))
screen = (scripts / "ProfileCanvas.cs").read_text(encoding="utf-8")
needed.update(re.findall(r'Local\("([^"@]+)"\)', screen))
needed.update(re.findall(r'@([A-Za-z ]+)=', screen))
needed.update({"Trowel", "Seeds", "Water left", "Herbs"})
needed.update(re.findall(r'"([^"]+)"',section("ProfileCanvas","string help=", "Caption(Area(box")))
needed.update({"Ground floor","Upstairs","Outside","Locked","Complete","View","What if?", "Go downstairs"})
needed.update(re.findall(r'"([^"]*)"',section("StreetGuidance","string[] GuideNames=", "};"))[1:3])
needed.update(re.findall(r'"([^"]*)"',section("StreetGuidance","string[] GuideNames=", "};"))[4:7])
needed.update(re.findall(r'"([^"]+)"',section("StreetGuidance","string[] FamilyNames=", "};")))
needed.update(re.findall(r'new\(Clip\.\w+,"([^"]+)"', (scripts/"LessonSequence.cs").read_text()))
needed.update(re.findall(r'"([^"]+)"',section("StoryLessons","void DrawLesson(", "void ReviewLesson(")))
needed.update(re.findall(r'"([^"]+)"',section("ProfileCanvas","void Control(float", "if(guide)")))
for key in ("Bin","Residual bin","Local waste bin"):
    if ar[key]!="سلة القمامة": raise ValueError("Inconsistent bin label "+key)
missing = needed - en.keys()
if missing:
    raise ValueError("Untranslated lobby states " + str(missing))
print(f"Checked {len(en)} paired strings, {len(needed)} reachable keys and both UI languages.")

# Arabic image labels are retained for rollback only. The live UI reads TMP copy.
for script in scripts.rglob("*.cs"):
    if re.search(r'"(?:Maadi/(?:StoryAR|MarketAR)|Arabic/)',script.read_text(encoding="utf-8")):
        raise ValueError("Retired Arabic text texture in " + str(script))
for face in ("Zar3aDisplay", "Zar3aReading", "Zar3aKufi"):
    if not (assets / "Resources" / (face + ".ttf")).is_file():
        raise ValueError("Missing TMP face " + face)
