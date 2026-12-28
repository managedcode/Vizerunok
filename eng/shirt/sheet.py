#!/usr/bin/env python3
# sheet.py contact <out.png> <cols> <cell_height> label=path [label=path ...]
# sheet.py compare <out.png> <front.png> <notes.txt> <title>
import sys, textwrap
from PIL import Image, ImageDraw, ImageFont


def font(sz, bold=False):
    for f in ("/System/Library/Fonts/Helvetica.ttc", "/System/Library/Fonts/Supplemental/Arial.ttf"):
        try:
            return ImageFont.truetype(f, sz, index=1 if (bold and f.endswith(".ttc")) else 0)
        except Exception:
            pass
    return ImageFont.load_default()


mode = sys.argv[1]
if mode == "contact":
    out, cols, ch = sys.argv[2], int(sys.argv[3]), int(sys.argv[4])
    items = [a.split("=", 1) for a in sys.argv[5:]]
    ims = []
    for label, path in items:
        im = Image.open(path).convert("RGB")
        im = im.resize((round(im.width * ch / im.height), ch), Image.LANCZOS)
        ims.append((label, im))
    cw = max(im.width for _, im in ims); pad = 16; lab = 44
    rows = (len(ims) + cols - 1) // cols
    sheet = Image.new("RGB", (cols * (cw + pad) + pad, rows * (ch + lab + pad) + pad), (246, 246, 244))
    d = ImageDraw.Draw(sheet); f = font(26)
    for k, (label, im) in enumerate(ims):
        x = pad + (k % cols) * (cw + pad); y = pad + (k // cols) * (ch + lab + pad)
        sheet.paste(im, (x + (cw - im.width) // 2, y))
        d.text((x + 4, y + ch + 8), label, fill=(30, 30, 30), font=f)
    sheet.save(out); print("wrote", out, sheet.size)
elif mode == "compare":
    out, front, notes, title = sys.argv[2:6]
    im = Image.open(front).convert("RGB")
    H = 1600
    im = im.resize((round(im.width * H / im.height), H), Image.LANCZOS)
    tw = 1150
    sheet = Image.new("RGB", (im.width + tw, H), (250, 250, 248))
    sheet.paste(im, (0, 0))
    d = ImageDraw.Draw(sheet)
    x = im.width + 36; y = 34
    d.text((x, y), title, fill=(20, 20, 20), font=font(38, True)); y += 62
    fb = font(24, True); fn = font(23)
    for line in open(notes, encoding="utf-8").read().split("\n"):
        if not line.strip():
            y += 12; continue
        if line.startswith("# "):
            y += 8; d.text((x, y), line[2:], fill=(20, 20, 20), font=fb); y += 34; continue
        col = (40, 40, 40)
        if line.startswith("[ok]"):
            col = (20, 110, 50)
        elif line.startswith("[~]"):
            col = (160, 110, 0)
        elif line.startswith("[x]"):
            col = (170, 30, 30)
        for i, w in enumerate(textwrap.wrap(line, 92)):
            d.text((x + (0 if i == 0 else 46), y), w, fill=col, font=fn); y += 29
    sheet.save(out); print("wrote", out, sheet.size)
