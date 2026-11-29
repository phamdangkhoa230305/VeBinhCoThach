"""Shared input contract for training and inference, not game artwork editing."""
from io import BytesIO
import numpy as np
from PIL import Image, ImageOps, UnidentifiedImageError

IMAGE_SIZE = 64
MAX_PIXELS = 4_194_304

def preprocess_png(content: bytes) -> np.ndarray:
    try:
        with Image.open(BytesIO(content)) as source:
            if source.format != 'PNG' or source.width * source.height > MAX_PIXELS:
                raise ValueError('Use PNG up to 4 megapixels.')
            image = source.convert('RGBA')
            # Contract: dark strokes on white/transparent background.
            white = Image.new('RGBA', image.size, 'white')
            white.alpha_composite(image)
            ink = ImageOps.invert(white.convert('L'))
            bbox = ink.point(lambda v: 255 if v > 32 else 0).getbbox()
            if bbox is None:
                raise ValueError('The drawing is empty.')
            cropped = ink.crop(bbox)
            side = max(cropped.size)
            padding = max(4, round(side * .15))
            square = Image.new('L', (side + padding * 2, side + padding * 2), 0)
            square.paste(cropped, ((square.width-cropped.width)//2, (square.height-cropped.height)//2))
            result = square.resize((IMAGE_SIZE, IMAGE_SIZE), Image.Resampling.LANCZOS)
            return np.asarray(result, dtype=np.float32)[..., None] / 255.0
    except (UnidentifiedImageError, OSError, Image.DecompressionBombError) as exc:
        raise ValueError('Cannot decode this PNG.') from exc
