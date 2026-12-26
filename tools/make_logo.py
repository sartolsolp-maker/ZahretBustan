"""يولد الشعار وأيقونة التطبيق (pip install pillow arabic-reshaper python-bidi)."""
import math, pathlib, arabic_reshaper
from bidi.algorithm import get_display
from PIL import Image, ImageDraw, ImageFont
res = pathlib.Path(__file__).resolve().parent.parent / "Assets/_Project/Resources"
GREEN, LIGHT, GOLD = (8, 100, 50), (90, 160, 45), (250, 180, 20)

def mark(d, cx, cy):
    for i in range(9):
        a = math.radians(180 + i * 22.5)
        d.line([(cx + 95 * math.cos(a), cy + 95 * math.sin(a)), (cx + 150 * math.cos(a), cy + 150 * math.sin(a))], fill=GOLD, width=14)
    d.pieslice([cx - 80, cy - 80, cx + 80, cy + 80], 180, 360, fill=GOLD)
    def leaf(tip, color):
        bx, by = cx, cy + 130
        dx, dy = tip[0] - bx, tip[1] - by
        side = [(i / 24, math.sin(math.pi * i / 24) * 0.28) for i in range(25)]
        pts = [(bx + dx * t - dy * w, by + dy * t + dx * w) for t, w in side]
        pts += [(bx + dx * t + dy * w, by + dy * t - dx * w) for t, w in reversed(side)]
        d.polygon(pts, fill=color, outline="white", width=5)
    leaf((cx - 190, cy + 20), GREEN)
    leaf((cx + 190, cy + 20), GREEN)
    leaf((cx, cy - 30), LIGHT)

def text(d, y, s, size, color):
    f = ImageFont.truetype(str(res / "Fonts/DejaVuSans-Bold.ttf"), size, layout_engine=ImageFont.Layout.BASIC)
    d.text((512, y), get_display(arabic_reshaper.reshape(s)), font=f, fill=color, anchor="mm")

logo = Image.new("RGB", (1024, 768), "white")
d = ImageDraw.Draw(logo)
mark(d, 512, 200)
text(d, 500, "زهرة بستان", 140, GREEN)
text(d, 650, "ZAHRET BUSTAN", 70, GREEN)
logo.save(res / "logo.png", optimize=True)
icon = Image.new("RGB", (512, 512), "white")
mark(ImageDraw.Draw(icon), 256, 230)
icon.save(res / "icon.png", optimize=True)

# أيقونات المنتجات (علامة زهرة بستان)
items = [("دبس", "can", (190, 30, 25)), ("أرز مصري", "bag", (40, 110, 170)), ("أرز كبسة", "bag", (225, 150, 30)), ("كاتشب", "bottle", (215, 25, 25)),
         ("مخللات", "jar", (90, 135, 40)), ("شطة", "bottle", (230, 80, 20)), ("حلاوة", "box", (190, 150, 100)), ("مربى", "jar", (115, 15, 55))]
for n, (name, shape, color) in enumerate(items):
    im = Image.new("RGB", (256, 256), "white")
    d = ImageDraw.Draw(im)
    if shape == "bottle":
        d.rectangle([108, 14, 148, 60], fill=GREEN)
        d.rounded_rectangle([75, 50, 181, 244], 30, fill=color)
    elif shape == "jar":
        d.rectangle([66, 30, 190, 60], fill=GOLD)
        d.rounded_rectangle([50, 56, 206, 244], 26, fill=color)
    elif shape == "bag":
        d.polygon([(55, 25), (201, 25), (215, 244), (41, 244)], fill=color)
    else:
        d.rounded_rectangle([45, 45, 211, 235], 14 if shape == "can" else 4, fill=color)
    d.rectangle([60, 110, 196, 190], fill="white")
    d.ellipse([112, 72, 144, 104], fill=GOLD)
    f = ImageFont.truetype(str(res / "Fonts/DejaVuSans-Bold.ttf"), 30, layout_engine=ImageFont.Layout.BASIC)
    d.text((128, 150), get_display(arabic_reshaper.reshape(name)), font=f, fill=GREEN, anchor="mm")
    im.save(res / ("product%d.png" % n), optimize=True)
