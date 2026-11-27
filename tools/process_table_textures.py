"""Chuyển texture bàn mơ (ElevenLabs, webp) sang PNG nhỏ cho Unity.

docs/art/source/table/*.webp -> Assets/_Project/Art/Table/*.png
- tex_*, print_*: thu nhỏ (cạnh dài tối đa MAX, bàn gỗ gấp đôi) cho hợp chất PS1.
- decal_*: nền trắng -> trong suốt, máu đỏ tươi ép về đỏ sẫm.
Chạy: python tools/process_table_textures.py
"""
from pathlib import Path
from PIL import Image

ROOT = Path(__file__).resolve().parent.parent
SRC = ROOT / "docs/art/source/table"
OUT = ROOT / "Assets/_Project/Art/Table"
MAX = 256
BIG = {"tex_dream_table_wood": 512, "tex_dream_tray_steel": 512}
BLOOD = (70, 4, 8)   # đỏ sẫm, máu khô


def shrink(im, limit):
    im = im.copy()
    im.thumbnail((limit, limit), Image.LANCZOS)
    return im


def decal(im):
    """Alpha theo độ "khác trắng" (255 - kênh nhỏ nhất); màu kéo về BLOOD theo độ đậm gốc."""
    rgb = im.convert("RGB")
    px = []
    for r, g, b in rgb.getdata():
        a = min(255, int((255 - min(r, g, b)) * 1.6))
        k = r / 255  # vùng máu loãng (sáng) giữ chút đỏ, vùng đặc về sẫm
        px.append((int(BLOOD[0] + (r - BLOOD[0]) * 0.35 * k), int(g * 0.2), int(b * 0.2), a))
    out = Image.new("RGBA", rgb.size)
    out.putdata(px)
    return out


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    for f in sorted(SRC.glob("*.webp")):
        if f.stem.endswith("_v1"):
            continue   # bản cũ giữ để so sánh
        im = Image.open(f)
        # Hình khắc trên khay chiếm nửa màn hình nên cần nét hơn.
        im = shrink(im, BIG.get(f.stem, 384 if f.stem.startswith("print_") else MAX))
        if f.stem.startswith("decal_"):
            im = decal(im)
            assert im.getpixel((0, 0))[3] < 40, f"{f.name}: góc phải gần trong suốt"
        else:
            im = im.convert("RGB")
        im.save(OUT / (f.stem + ".png"))
        print(f.stem, im.size)


if __name__ == "__main__":
    main()
