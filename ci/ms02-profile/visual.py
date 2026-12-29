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
    if magenta: flags.append("magenta")
    if dark >= .02: flags.append("dark")
    if dominant >= .35: flags.append("flat")
    if not .28 <= mean <= .78: flags.append("luma")
    return (f"{path.stem} {image.width}x{image.height} magenta={magenta} "
            f"black={dark:.3%} dominant={dominant:.3%} luma={mean:.4f} "
            + (",".join(flags) if flags else "OK")), magenta

if __name__ == "__main__":
    root = Path(sys.argv[1])
    results = [examine(path) for path in sorted(root.glob("*.png"))]
    (root / "visual.txt").write_text("\n".join(row for row, _ in results) + "\n")
    for row, _ in results:
        if not row.endswith("OK"):
            print("Review", row)
    print("Visual frames", len(results))
    sys.exit(int(not results or any(n for _, n in results)))
