"""Texture dinh thự (ElevenLabs, webp) -> PNG nhỏ kiểu PS1, và texture Desmond.

docs/art/source/mansion/*.webp -> Assets/_Project/Art/Mansion/*.png
Desmond: lấy texture nhân vật CC0 (32dev3), thay áo hoodie xám bằng vải blouse dính máu (tex_coat),
quần jean xanh -> quần sẫm, da ngả tái.
Chạy: python tools/process_mansion_textures.py
"""
from pathlib import Path
from PIL import Image
import colorsys

ROOT = Path(__file__).resolve().parent.parent
SRC = ROOT / "docs/art/source/mansion"
OUT = ROOT / "Assets/_Project/Art/Mansion"
MODELS = ROOT / "Assets/_Project/Art/Models/Desmond"
SIZE = {"tex_door": (160, 288), "painting": (192, 256), "cult_book_cover": (192, 256), "cult_book_page": (384, 512)}


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    for f in sorted(SRC.glob("*.webp")):
        im = Image.open(f).convert("RGB")
        im = im.resize(SIZE.get(f.stem, (256, 256)), Image.LANCZOS)
        im.save(OUT / (f.stem + ".png"))
        print(f.stem, im.size)
    desmond()


def desmond():
    base = Image.open(MODELS / "psx-male-character-texture.png").convert("RGB")
    coat = Image.open(SRC / "tex_coat.webp").convert("RGB").resize(base.size, Image.LANCZOS)
    w, h = base.size
    px, cp = base.load(), coat.load()
    changed = 0
    for y in range(h):
        for x in range(w):
            r, g, b = px[x, y]
            hh, s, v = colorsys.rgb_to_hsv(r / 255, g / 255, b / 255)
            if s < 0.12 and 0.15 < v < 0.75 and y > h * 0.6:
                # Áo hoodie xám -> vải blouse, giữ độ tối nếp gấp gốc.
                cr, cg, cb = cp[x, y]
                k = 0.55 + v * 0.6
                px[x, y] = (min(255, int(cr * k)), min(255, int(cg * k)), min(255, int(cb * k)))
                changed += 1
            elif 0.5 < hh < 0.7 and s > 0.25:
                # Quần jean xanh -> vải sẫm.
                px[x, y] = (int(30 + v * 30), int(26 + v * 26), int(24 + v * 22))
                changed += 1
            elif 0.0 < hh < 0.12 and 0.2 < s < 0.6 and v > 0.45:
                # Da: tái, hơi xanh xám.
                px[x, y] = (int(r * 0.82), int(g * 0.84), int(b * 0.86 + 8))
    assert changed > 500, "không nhận ra vùng áo/quần trong texture gốc"
    base.save(MODELS / "desmond-texture.png")
    print("desmond", changed)


if __name__ == "__main__":
    main()
