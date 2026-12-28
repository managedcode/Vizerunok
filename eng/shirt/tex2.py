#!/usr/bin/env python3
# tex2.py <manifest.json> <checker|trial> <out.png> [size] [dark]   (v2: transparent RGBA layer to lay over the scanned linen;
# 'dark' swaps black thread for white, for black linen)
# Builds a test texture from a zone manifest (system Python + Pillow, no Blender needed).
#   checker: linen base, one flat colour per zone, square-cell checker, arrows pointing "up"
#   trial:   off-white linen with red-and-black geometric embroidery in every zone
import json, sys, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageFont

man = json.load(open(sys.argv[1])); mode = sys.argv[2]; out = sys.argv[3]
S = int(sys.argv[4]) if len(sys.argv) > 4 else 4096
SS = 2 if S <= 2048 else 1                      # supersampling for the small size
DARK = len(sys.argv) > 5 and sys.argv[5] == 'dark'
W = S * SS
LINEN = (233, 226, 210)
RED = (186, 28, 34, 255); BLACK = (236, 232, 222, 255) if DARK else (28, 24, 24, 255)
LINEN = (0, 0, 0, 0)

img = Image.new("RGBA", (W, W), (0, 0, 0, 0))
d = ImageDraw.Draw(img)
PXCM = W / man["atlas_cm"]                      # pixels per centimetre


def rect_px(z):
    u0, v0, u1, v1 = z["uv"]
    return u0 * W, v0 * W, u1 * W, v1 * W


def linen_noise(im):
    """Cheap woven look: low-amplitude horizontal/vertical thread streaks."""
    rnd = random.Random(7)
    w, h = im.size
    n1 = Image.effect_noise((w // 2, h // 24), 30).resize((w, h), Image.BILINEAR)
    n2 = Image.effect_noise((w // 24, h // 2), 30).resize((w, h), Image.BILINEAR)
    n = Image.blend(n1, n2, 0.5)
    n = n.point(lambda v: 128 + (v - 128) * 0.30)
    r, g, b = im.split()
    from PIL import ImageChops
    def app(c):
        return ImageChops.add(c, n, scale=1.0, offset=-128)
    return Image.merge("RGB", (app(r), app(g), app(b)))


if mode == "checker":
    # faint panel outlines
    for p in man["panels"]:
        pts = [(u * W, v * W) for u, v in p["outline_uv"]]
        d.polygon(pts, outline=(150, 140, 120), fill=(240, 235, 222))
    hues = [(214, 69, 65), (65, 131, 215), (38, 166, 91), (245, 171, 53), (142, 68, 173), (22, 160, 133),
            (211, 84, 0), (52, 73, 94), (192, 57, 43), (41, 128, 185), (39, 174, 96), (243, 156, 18)]
    names = sorted(set(z.get("mirror_group", z["id"]) for z in man["zones"]))
    try:
        font = ImageFont.truetype("/System/Library/Fonts/Helvetica.ttc", int(0.9 * PXCM))
    except Exception:
        font = ImageFont.load_default()
    for z in man["zones"]:
        col = hues[names.index(z.get("mirror_group", z["id"])) % len(hues)]
        light = tuple(int(c + (255 - c) * 0.55) for c in col)
        x0, y0, x1, y1 = rect_px(z)
        cols, rows = z["cells"]
        cw = (x1 - x0) / cols; chh = (y1 - y0) / rows
        for r in range(rows):
            for c in range(cols):
                d.rectangle([x0 + c * cw, y0 + r * chh, x0 + (c + 1) * cw, y0 + (r + 1) * chh],
                            fill=col if (r + c) % 2 == 0 else light)
        d.rectangle([x0, y0, x1, y1], outline=(20, 20, 20), width=max(2, int(0.08 * PXCM)))
        # arrows pointing "up" (towards the top of the image = up on the body), one per ~4 cells
        step = max(1, cols // 6)
        for c in range(0, cols, step):
            cx = x0 + (c + 0.5) * cw
            a = min(cw, y1 - y0) * 0.36
            cy = (y0 + y1) / 2
            d.polygon([(cx, cy - a), (cx - a * 0.7, cy + a * 0.6), (cx + a * 0.7, cy + a * 0.6)], fill=(15, 15, 15))
elif mode == "trial":
    d = ImageDraw.Draw(img)

    def diamond(cx, cy, r, fill):
        d.polygon([(cx, cy - r), (cx + r, cy), (cx, cy + r), (cx - r, cy)], fill=fill)

    def motif(cx, cy, s, k=0):
        """One square embroidery cell of side s centred at (cx, cy)."""
        r = s * 0.46
        diamond(cx, cy, r, RED if k % 2 == 0 else BLACK)
        diamond(cx, cy, r * 0.62, LINEN)
        diamond(cx, cy, r * 0.36, BLACK if k % 2 == 0 else RED)
        q = s * 0.10
        for sx, sy in ((-1, -1), (1, -1), (-1, 1), (1, 1)):
            d.rectangle([cx + sx * s * 0.40 - q, cy + sy * s * 0.40 - q, cx + sx * s * 0.40 + q, cy + sy * s * 0.40 + q],
                        fill=BLACK if k % 2 == 0 else RED)

    def zigzag(x0, x1, y, amp, period, col, width):
        n = max(1, round((x1 - x0) / period)); p = (x1 - x0) / n
        pts = []
        for i in range(n * 2 + 1):
            pts.append((x0 + i * p / 2, y + (amp if i % 2 else -amp)))
        d.line(pts, fill=col, width=max(1, int(width)), joint="curve")

    def vzigzag(y0, y1, x, amp, period, col, width):
        n = max(1, round((y1 - y0) / period)); p = (y1 - y0) / n
        d.line([(x + (amp if i % 2 else -amp), y0 + i * p / 2) for i in range(n * 2 + 1)], fill=col, width=max(1, int(width)), joint="curve")

    for z in man["zones"]:
        x0, y0, x1, y1 = rect_px(z)
        cols, rows = z["cells"]
        cw = (x1 - x0) / cols; chh = (y1 - y0) / rows
        kind = z.get("kind", "band")
        lw = max(1, 0.12 * PXCM)
        if kind == "swatch":
            d.rectangle([x0, y0, x1, y1], fill=RED)
        elif kind == "band":
            if rows == 1:
                d.line([(x0, y0 + lw), (x1, y0 + lw)], fill=RED, width=int(lw * 1.5))
                d.line([(x0, y1 - lw), (x1, y1 - lw)], fill=RED, width=int(lw * 1.5))
                for c in range(cols):
                    motif(x0 + (c + 0.5) * cw, (y0 + y1) / 2, min(cw, chh) * 0.74, c)
            else:
                # dense multi-row band: border rows of zigzag, centre rows of motifs
                for r in range(rows):
                    cy = y0 + (r + 0.5) * chh
                    if r in (0, rows - 1):
                        d.line([(x0, cy - chh * 0.32), (x1, cy - chh * 0.32)], fill=BLACK, width=int(lw))
                        d.line([(x0, cy + chh * 0.32), (x1, cy + chh * 0.32)], fill=BLACK, width=int(lw))
                        zigzag(x0, x1, cy, chh * 0.2, cw, RED, lw * 2.2)
                    else:
                        for c in range(cols):
                            motif(x0 + (c + 0.5) * cw, cy, min(cw, chh) * 0.98, c + r)
        elif kind == "field":
            # sparse field: diamonds on a staggered lattice
            for r in range(rows):
                for c in range(cols):
                    if (r + c) % 2 == 0:
                        cx = x0 + (c + 0.5) * cw; cy = y0 + (r + 0.5) * chh
                        diamond(cx, cy, cw * 0.30, RED if (r // 2 + c // 2) % 2 == 0 else BLACK)
                        diamond(cx, cy, cw * 0.14, LINEN)
        elif kind == "panel":
            # vertical hero panel: framed column of motifs
            d.line([(x0 + lw, y0), (x0 + lw, y1)], fill=BLACK, width=int(lw * 1.5))
            d.line([(x1 - lw, y0), (x1 - lw, y1)], fill=BLACK, width=int(lw * 1.5))
            vzigzag(y0, y1, x0 + cw * 0.28, cw * 0.12, chh / 2, RED, lw * 2)
            vzigzag(y0, y1, x1 - cw * 0.28, cw * 0.12, chh / 2, RED, lw * 2)
            for r in range(rows):
                for c in range(cols):
                    motif(x0 + (c + 0.5) * cw, y0 + (r + 0.5) * chh, min(cw, chh) * (0.9 if cols > 1 else 0.62), r + c)
        elif kind == "vband":
            for r in range(rows):
                motif((x0 + x1) / 2, y0 + (r + 0.5) * chh, min(cw, chh) * 0.8, r)
            d.line([(x0 + lw, y0), (x0 + lw, y1)], fill=RED, width=int(lw * 1.5))
            d.line([(x1 - lw, y0), (x1 - lw, y1)], fill=RED, width=int(lw * 1.5))

if SS > 1:
    img = img.resize((S, S), Image.LANCZOS)
img.save(out)
print("wrote", out, img.size)
