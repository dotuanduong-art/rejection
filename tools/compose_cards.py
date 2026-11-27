"""Ghép ảnh mặt bài vào khung chung rồi xuất PNG cho Unity.

Chạy từ gốc dự án:  python tools/compose_cards.py
Nguồn: docs/art/source/cards/card_<id>.webp (hoặc .png), khung: card_frame.webp
Đích:  Assets/_Project/Art/Cards/card_<id>.png (512x788) + docs/art/cards_ch1_sheet.jpg
Tên lá in thẳng vào cuộn giấy của khung bằng EB Garamond, lấy từ Chapter1Content.cs
(nên đổi tên lá xong phải chạy lại script này).
"""
import glob
import os
import re

import numpy as np
from PIL import Image, ImageChops, ImageDraw, ImageFont

SRC = "docs/art/source/cards"
DST = "Assets/_Project/Art/Cards"
OUT_SIZE = (512, 788)
PARCHMENT = (242, 228, 200)
BACKS = {"card_back", "card_back_infected_lok"}  # mặt sau: giữ nguyên, không ghép khung
FONT = "Assets/_Project/Art/Fonts/EBGaramond.ttf"
CONTENT = "Assets/_Project/Scripts/Core/Data/Chapter1Content.cs"
# Phần phẳng của cuộn giấy trong card_frame.webp (832x1280), đã chừa lề hai đầu.
NAME_BOX = (256, 1140, 574, 1196)
INK = (38, 20, 12)


def card_names():
    """id -> tên hiển thị, đọc từ CardData.Create(... name: "...") trong Chapter1Content.cs."""
    src = open(CONTENT, encoding="utf-8").read()
    names = dict(re.findall(r'CardData\.Create\("(\w+)".*?name: "([^"]+)"\)', src))
    # Ký ức: khung và ảnh đã cho biết, bỏ tiền tố để tên to hơn.
    return {k: v.removeprefix("Ký ức: ") for k, v in names.items()}


def garamond(size):
    f = ImageFont.truetype(FONT, size)
    f.set_variation_by_axes([620])   # EB Garamond biến thể: wght 400..800
    return f


def fit_font(text, box_w, box_h):
    """Mọi tên cùng một cỡ (đo bằng chữ cao nhất có dấu), chỉ tên quá dài mới co lại cho vừa bề ngang."""
    size = box_h
    while size > 8:
        l, t, r, b = garamond(size).getbbox("Ấgy")
        if b - t <= box_h * 1.1:   # dấu tiếng Việt được phép chạm mép cuộn
            break
        size -= 1
    while size > 8:
        l, t, r, b = garamond(size).getbbox(text)
        if r - l <= box_w:
            break
        size -= 1
    return garamond(size)


def draw_name(card, text):
    """In tên giữa cuộn giấy: mực nâu đen, thêm một lớp sáng lệch 1px xuống dưới như chữ in lún vào giấy."""
    x0, y0, x1, y1 = NAME_BOX
    f = fit_font(text, x1 - x0, y1 - y0)
    d = ImageDraw.Draw(card, "RGBA")
    cx, cy = (x0 + x1) / 2, (y0 + y1) / 2
    d.text((cx, cy + 1.5), text, font=f, fill=(255, 244, 220, 110), anchor="mm")
    d.text((cx, cy), text, font=f, fill=INK + (255,), anchor="mm")



def find_window(frame):
    """Ô trống (màu trắng) ở giữa khung: dò từ tâm ra 4 phía."""
    g = np.asarray(frame.convert("L")) > 235
    h, w = g.shape
    cy, cx = h // 2, w // 2
    assert g[cy, cx], "tâm khung phải là ô trống"
    top = cy
    while top > 0 and g[top - 1, cx]: top -= 1
    bot = cy
    while bot < h - 1 and g[bot + 1, cx]: bot += 1
    left = cx
    while left > 0 and g[cy, left - 1]: left -= 1
    right = cx
    while right < w - 1 and g[cy, right + 1]: right += 1
    return left, top, right + 1, bot + 1


def crop_art(art, aspect):
    """Bỏ viền cũ và băng tên của ảnh gốc (khoảng 6% trên, 10% dưới), cắt giữa theo tỉ lệ ô khung."""
    w, h = art.size
    y0, y1 = int(h * 0.06), int(h * 0.90)
    cw = int((y1 - y0) * aspect)
    x0 = (w - cw) // 2
    return art.crop((x0, y0, x0 + cw, y1))


def compose(art, frame, win):
    x0, y0, x1, y1 = win
    card = frame.convert("RGB").copy()
    inner = crop_art(art, (x1 - x0) / (y1 - y0)).resize((x1 - x0, y1 - y0), Image.LANCZOS)
    # Nhuộm tông giấy da để ảnh nền trắng không lệch so với cả bộ.
    inner = ImageChops.multiply(inner, Image.new("RGB", inner.size, PARCHMENT))
    card.paste(inner, (x0, y0))
    # Phủ lại phần khung không trắng (hoa văn tràn vào mép ô) lên trên ảnh.
    f = np.asarray(frame.convert("RGB"))
    mask = Image.fromarray(((f.min(axis=2) <= 235) * 255).astype("uint8"))
    card.paste(frame.convert("RGB"), (0, 0), mask)
    return card


def main():
    frame = Image.open(f"{SRC}/card_frame.webp")
    win = find_window(frame)
    os.makedirs(DST, exist_ok=True)
    names = sorted({os.path.splitext(os.path.basename(p))[0] for p in glob.glob(f"{SRC}/card_*.*")})
    names = [n for n in names if not n.endswith(("_alt", "_v1")) and n != "card_frame"]
    thumbs = []
    titles = card_names()
    for n in names:
        src = next(p for p in (f"{SRC}/{n}.png", f"{SRC}/{n}.webp") if os.path.exists(p))
        art = Image.open(src).convert("RGB")
        card = art if n in BACKS else compose(art, frame, win)
        if n not in BACKS:
            title = titles.get(n.removeprefix("card_"))
            assert title, f"{n}: không tìm thấy tên trong {CONTENT}"
            draw_name(card, title)
        card = card.resize(OUT_SIZE, Image.LANCZOS)
        card.save(f"{DST}/{n}.png")
        thumbs.append(card.resize((260, 400), Image.LANCZOS))
    cols = 6
    rows = (len(thumbs) + cols - 1) // cols
    sheet = Image.new("RGB", (cols * 270 + 10, rows * 410 + 10), (12, 10, 10))
    for i, t in enumerate(thumbs):
        sheet.paste(t, (10 + (i % cols) * 270, 10 + (i // cols) * 410))
    sheet.save("docs/art/cards_ch1_sheet.jpg", quality=88)
    print(len(names), "lá:", ", ".join(names), "| ô khung:", win)


if __name__ == "__main__":
    main()
