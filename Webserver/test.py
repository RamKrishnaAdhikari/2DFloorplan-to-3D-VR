from image_preprocessing import imagePreprocess
from PIL import Image

image = Image.open('image.png')
preprocessor = imagePreprocess(image)

preprocessor.resize()
preprocessor.remove_transparency()
preprocessor.force_black_white()
preprocessor.denoise()
preprocessor.save_image_debug("processed_image.png")
