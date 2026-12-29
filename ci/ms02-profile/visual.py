"""Report the visual checklist in native pixel space, including parchment outliers."""
from pathlib import Path
import sys
from PIL import Image, ImageStat

def examine(path):
    with Image.open(path) as source:
        image = source.convert("RGB")
    pixels = image.width * image.height
    gray = image.convert("L")
    dark = sum(gray.histogram()[:10]) / pixels
    mean = ImageStat.Stat(gray).mean[0] / 255
    counts = image.getcolors(pixels)
    dominant = max(n for n, _ in counts) / pixels
    magenta = sum(n for n, rgb in counts if rgb == (255, 0, 255))
    flags = []
    # Inspect the two rendered photos, excluding the card borders, badges and
    # captions. A valid GPU allocation can still produce an empty photograph.
    if path.stem.startswith(("Neutral", "ArOutcomes", "EnOutcomes")):
        w, h = gray.size
        for center in (.275, .725):
            photo = gray.crop((int(w*(center-.05)), int(h*.325),
                               int(w*(center+.05)), int(h*.465)))
            if len(photo.getcolors(256)) < 8 or sum(photo.histogram()[:12]) > .5*photo.width*photo.height:
                flags.append("blank-card")
    # The Dig fixture returns from the map and switches language. Its yellow
    # action button must contain visible ink after replacing the Arabic label.
    if path.stem in ("ArHud1280", "EnHud1280"):
        w, h = gray.size
        action = gray.crop((int(.78*w), int(.825*h), int(.94*w), int(.913*h)))
        if sum(action.histogram()[:105]) < .015*action.width*action.height:
            flags.append("blank-action")
    if magenta: flags.append("magenta")
    if dark >= .02: flags.append("dark")
    if dominant >= .35: flags.append("flat")
    if not .28 <= mean <= .78: flags.append("luma")
    return (f"{path.stem} {image.width}x{image.height} magenta={magenta} "
            f"black={dark:.3%} dominant={dominant:.3%} luma={mean:.4f} "
            + (",".join(flags) if flags else "OK")), bool(magenta or "blank-card" in flags or "blank-action" in flags)

if __name__ == "__main__":
    root = Path(sys.argv[1])
    results = [examine(path) for path in sorted(root.glob("*.png"))]
    (root / "visual.txt").write_text("\n".join(row for row, _ in results) + "\n")
    for row, _ in results:
        if not row.endswith("OK"):
            print("Review", row)
    print("Visual frames", len(results))
    sys.exit(int(not results or any(n for _, n in results)))
