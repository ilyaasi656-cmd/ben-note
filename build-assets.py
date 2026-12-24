"""Build the Ben Note cover image and app icon from assets/cover-raw.jpg."""
from PIL import Image, ImageDraw, ImageFont, ImageFilter
import os

BASE = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'assets')
RAW = os.path.join(BASE, 'cover-raw.jpg')
INK = (31, 77, 64, 255)      # deep ink green
CREAM = (247, 241, 227, 255) # warm paper
ACCENT = (196, 120, 38, 255) # amber

img = Image.open(RAW).convert('RGB')
# centre crop to square
w, h = img.size
s = min(w, h)
img = img.crop(((w - s) // 2, (h - s) // 2, (w + s) // 2, (h + s) // 2)).resize((1024, 1024), Image.LANCZOS)

# ---------- cover.png (with title) ----------
cover = img.convert('RGBA')
overlay = Image.new('RGBA', cover.size, (0, 0, 0, 0))
d = ImageDraw.Draw(overlay)
font_big = ImageFont.truetype(r'C:\Windows\Fonts\segoeuib.ttf', 118)
font_small = ImageFont.truetype(r'C:\Windows\Fonts\segoeuib.ttf', 36)

title = 'Ben Note'
sub = 'Notes on paper'
tb = d.textbbox((0, 0), title, font=font_big)
tw, th = tb[2] - tb[0], tb[3] - tb[1]
sb = d.textbbox((0, 0), sub, font=font_small)
sw, sh = sb[2] - sb[0], sb[3] - sb[1]

pad_x, pad_y = 54, 34
box_w = max(tw, sw) + pad_x * 2
box_h = th + sh + pad_y * 2 + 26
bx0 = (1024 - box_w) // 2
by0 = 1024 - box_h - 54
d.rounded_rectangle((bx0, by0, bx0 + box_w, by0 + box_h), radius=34, fill=(247, 241, 227, 236),
                    outline=(31, 77, 64, 90), width=3)
d.text(((1024 - tw) // 2 - tb[0], by0 + pad_y - tb[1]), title, font=font_big, fill=INK)
line_y = by0 + pad_y + th + 16
d.rounded_rectangle((512 - 46, line_y, 512 + 46, line_y + 6), radius=3, fill=ACCENT)
d.text(((1024 - sw) // 2 - sb[0], line_y + 22 - sb[1]), sub, font=font_small, fill=(70, 70, 66, 255))

cover = Image.alpha_composite(cover, overlay).convert('RGB')
cover.save(os.path.join(BASE, 'cover.png'), optimize=True)

# small previews
prev = cover.copy()
prev.thumbnail((520, 520), Image.LANCZOS)
prev.save(os.path.join(BASE, '_preview_cover.jpg'), quality=82)

# ---------- icon.ico + icon.png (art only, rounded corners) ----------
icon_src = img.resize((512, 512), Image.LANCZOS).convert('RGBA')
mask = Image.new('L', (512, 512), 0)
md = ImageDraw.Draw(mask)
md.rounded_rectangle((0, 0, 511, 511), radius=112, fill=255)
icon_src.putalpha(mask)
icon_src.save(os.path.join(BASE, 'icon.png'), optimize=True)

sizes = [16, 24, 32, 48, 64, 128, 256]
icon_src.save(os.path.join(BASE, 'icon.ico'), format='ICO', sizes=[(x, x) for x in sizes])

ip = icon_src.copy()
ip.thumbnail((256, 256), Image.LANCZOS)
bg = Image.new('RGB', ip.size, (255, 255, 255))
bg.paste(ip, (0, 0), ip)
bg.save(os.path.join(BASE, '_preview_icon.jpg'), quality=85)
print('OK')
