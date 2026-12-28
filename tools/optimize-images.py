"""Makes the light copies of the site's pictures that the pages load.

Run it after changing a picture, and commit what it writes:

    python tools/optimize-images.py        (needs Pillow 11.3 or newer: pip install pillow)

The full-size pictures of the program are not in this repository (100 MB): they are in the Screenshots folder beside it,
Screenshots/{Desktop,Mobile}/{Arabic,English}-{Light,Dark}/NNN-name.png. Every name goes in Components/Site/ScreenCatalog.cs.
The widths here have to match the ones in the pages (HeroSection, ShowcaseSection, Screens and TestimonialsSection).
"""
import re
from concurrent.futures import ProcessPoolExecutor
from pathlib import Path

from PIL import Image, ImageOps

IMAGES = Path(__file__).resolve().parent.parent / "wwwroot" / "images"

# The SeeCash logo at full size: the site's own icons are made from it.
BRAND = Path(__file__).resolve().parent / "brand"

# Pictures of the program: the widths of every one, then the extra ones of the home page's gallery with its pictures.
# A picture that is smaller than a width keeps its own size, under that width's name.
SCREENSHOTS = IMAGES.parents[2] / "Screenshots"
SCREENS = {
    "desktop": ((480, 1440), (320, 720), {
        "cashier", "dashboard", "products", "add-product", "categories", "invoices", "invoice-details", "installments",
        "wallet-dashboard", "add-user", "reports-sales"}),
    "mobile": ((420, 720), (200,), {
        "cashier-items-2", "cashier-items-3-cart-2", "home", "products", "invoices", "customers", "installments",
        "e-wallets", "reports-tab1", "more"}),
}

# Windows with no English texts: not on the site.
ARABIC_ONLY = {"price-checker-connection"}

# Customers' photos: width / height, then the part to keep (the same object-position as in TestimonialsSection), then the widths.
PHOTOS = {
    "naggar-shop": (16 / 11, 50, 40, (400, 800)),
    "quds-shop": (16 / 11, 38, 50, (400, 800)),
    "prince-shop": (16 / 11, 50, 78, (400, 800)),
    "zamzam-shop": (16 / 11, 50, 50, (400, 800)),
    "ataba-shop": (16 / 11, 50, 50, (400, 800)),
    "trend-system": (16 / 11, 50, 50, (400, 800)),
    "mostafa-shop": (16 / 11, 50, 50, (400, 800)),
    "zamzam-system": (4 / 5, 50, 50, (320,)),
    "naggar-system": (4 / 5, 50, 35, (320,)),
    "quds-system": (4 / 5, 50, 50, (320,)),
    "ebad-system": (4 / 5, 50, 50, (320,)),
}


def shrink(image, width):
    return image.resize((width, round(image.height * width / image.width)), Image.LANCZOS)


def save_avif(image, path, quality):
    # 4:4:4 keeps the coloured text of the screenshots sharp; a single thread writes the same file every time.
    image.save(path, quality=quality, subsampling="4:4:4", speed=6, max_threads=1)


def is_new(copy, original):
    """Making all of them takes ten minutes, so a copy newer than its picture is kept."""
    return copy.exists() and copy.stat().st_mtime >= original.stat().st_mtime


def screens():
    """Every (picture, where its copies go, their widths). A picture that one of the four sets lacks is left out of all."""
    for platform, (widths, extra, home) in SCREENS.items():
        sets = {
            ({"Arabic": "ar", "English": "en"}[lang], theme.lower()): {re.sub(r"^\d+-", "", path.stem): path for path in folder.glob("*.png")}
            for lang in ("Arabic", "English") for theme in ("Light", "Dark")
            if (folder := SCREENSHOTS / platform.capitalize() / f"{lang}-{theme}").is_dir()
        }
        for (lang, theme), pictures in sets.items():
            for name in sorted(set.intersection(*map(set, sets.values())) - ARABIC_ONLY):
                yield pictures[name], IMAGES / "screens" / platform / lang / theme / name, widths + (extra if name in home else ())


def screen(path, target, widths):
    widths = [width for width in widths if not is_new(target.with_name(f"{target.name}-{width}.avif"), path)]
    if not widths:
        return
    image = Image.open(path)
    if image.mode == "RGBA":  # rounded corners stay see-through
        image = image if image.getextrema()[3][0] < 255 else image.convert("RGB")
    else:
        image = image.convert("RGB")
    target.parent.mkdir(parents=True, exist_ok=True)
    for width in widths:
        save_avif(shrink(image, min(width, image.width)), target.with_name(f"{target.name}-{width}.avif"), 60 if width <= 720 else 62)


def photo(name, ratio, x, y, widths):
    path = IMAGES / "clients" / f"{name}.jpg"
    image = ImageOps.exif_transpose(Image.open(path)).convert("RGB")
    width, height = min(image.width, round(image.height * ratio)), min(image.height, round(image.width / ratio))
    left, top = round((image.width - width) * x / 100), round((image.height - height) * y / 100)
    image = image.crop((left, top, left + width, top + height))
    for width in widths:
        save_avif(shrink(image, width), path.with_name(f"{name}-{width}.avif"), 55)


def logo():
    # The rounded icon for the pages and the browser tab; iPhones round the corners of the touch icon themselves.
    rounded = Image.open(BRAND / "seecash-icon.png").convert("RGBA")
    shrink(rounded, 120).save(IMAGES / "logo-120.webp", quality=90, method=6)
    shrink(rounded, 96).save(IMAGES / "icon-96.png", optimize=True)
    rounded.save(IMAGES / "Icon.ico", sizes=[(size, size) for size in (16, 32, 48, 256)])
    square = Image.open(BRAND / "seecash-icon-square.png").convert("RGB")
    shrink(square, 180).save(IMAGES / "icon-180.png", optimize=True)


if __name__ == "__main__":
    with ProcessPoolExecutor() as pool:
        jobs = [pool.submit(screen, *job) for job in screens()]
        jobs += [pool.submit(photo, name, *options) for name, options in PHOTOS.items()]
        jobs.append(pool.submit(logo))
        for job in jobs:
            job.result()
    made = list(IMAGES.rglob("*.avif"))
    print(f"{len(made)} AVIF pictures, {sum(path.stat().st_size for path in made) // 1024} KB")
