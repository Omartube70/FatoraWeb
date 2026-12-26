"""Makes the light copies of the site's pictures that the pages load.

Run it after adding or changing a picture in wwwroot/images, and commit what it writes:

    python tools/optimize-images.py        (needs Pillow 11.3 or newer: pip install pillow)

The originals stay where they are: the gallery opens them when a picture is enlarged, and a browser that can't show AVIF
gets them. The widths here have to match the ones in the pages (ShowcaseSection, HeroSection and TestimonialsSection).
"""
from concurrent.futures import ProcessPoolExecutor
from pathlib import Path

from PIL import Image, ImageOps

IMAGES = Path(__file__).resolve().parent.parent / "wwwroot" / "images"

# The SeeCash logo at full size: the site's own icons are made from it.
BRAND = Path(__file__).resolve().parent / "brand"

# Screenshots, by folder. A width larger than the original is written at the original's width.
SCREENS = {"desktop": (320, 720, 1280, 1920), "mobile": (200, 420, 720)}

# Customers' photos: width / height, then the part to keep (the same object-position as in TestimonialsSection), then the widths.
PHOTOS = {
    "naggar-shop": (16 / 11, 50, 40, (400, 800)),
    "quds-shop": (16 / 11, 38, 50, (400, 800)),
    "prince-shop": (16 / 11, 50, 78, (400, 800)),
    "naggar-system": (4 / 5, 50, 35, (320,)),
    "quds-system": (4 / 5, 50, 50, (320,)),
    "ebad-system": (4 / 5, 50, 50, (320,)),
}


def shrink(image, width):
    return image.resize((width, round(image.height * width / image.width)), Image.LANCZOS)


def save_avif(image, path, quality):
    # 4:4:4 keeps the coloured text of the screenshots sharp; a single thread writes the same file every time.
    image.save(path, quality=quality, subsampling="4:4:4", speed=6, max_threads=1)


def screen(path, widths):
    image = Image.open(path).convert("RGB")
    for width in {min(width, image.width) for width in widths}:
        save_avif(shrink(image, width), path.with_name(f"{path.stem}-{width}.avif"), 65 if width <= 720 else 70)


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
        jobs = [pool.submit(screen, path, widths) for folder, widths in SCREENS.items() for path in sorted((IMAGES / "screens" / folder).glob("*/*.png"))]
        jobs += [pool.submit(photo, name, *options) for name, options in PHOTOS.items()]
        jobs.append(pool.submit(logo))
        for job in jobs:
            job.result()
    made = list(IMAGES.rglob("*.avif"))
    print(f"{len(made)} AVIF pictures, {sum(path.stat().st_size for path in made) // 1024} KB")
