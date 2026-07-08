import numpy as np
from torchvision import transforms
from PIL import Image, ImageFilter
import cv2


class imagePreprocess:
    def __init__(self, image):
        self.image: Image = image

    def resize(self, max_size=800):
        self.image.thumbnail((max_size, max_size), Image.Resampling.LANCZOS)

    def force_black_white(self):
        self.image = self.image.convert('L')
        self.image = self.image.convert('RGB') # convert back to RGB for model compatibility


    def remove_transparency(self):
        #check if image has alpha channel
        if(self.image.mode in ('RGBA', 'LA') or (self.image.mode == 'P' and 'transparency' in self.image.info)):
            self.image = self.image.convert('RGBA')
            alpha = self.image.getchannel('A')

            rgb = self.image.convert('RGB')
            rgb.paste((255, 0, 255), mask=Image.eval(alpha, lambda a: 255 - a)) # temporary magenta as transparency

            reduced_palette = rgb.convert('P', palette=Image.WEB)
            colors = reduced_palette.getcolors()

            dominant_color = (255, 255, 255) #default to white
            if(colors):
                colors.sort(key=lambda x: x[0], reverse=True) # sort by frequency
                for _, i in colors:
                    rgb_vals = reduced_palette.getpalette()[i*3:i*3+3] # break down palette to one RGB value
                    if(rgb_vals != [255, 0, 255]): # ignore magenta -> only non-transparent colors
                        dominant_color = rgb_vals
                        break
            if(sum(dominant_color) > 400): # very light color value
                bg_color = (0, 0, 0) # black background
            else:
                bg_color = (255, 255, 255) # white background

            background = Image.new('RGB', self.image.size, bg_color)
            background.paste(self.image, mask=alpha) # composite image with background
            self.image = background
        else:
            self.image = self.image.convert('RGB')

    def denoise(self):
        cv_img = np.array(self.image)
        #convert to BGR for OpenCV
        cv_img = cv_img[:, :, ::-1].copy() 

        cv_denoised = cv2.fastNlMeansDenoisingColored(cv_img, None, 8, 8, 7, 21)

        #convert back to RGB
        cv_denoised = cv_denoised[:, :, ::-1].copy()
        self.image = Image.fromarray(cv_denoised)

    def get_processed_tensor(self):
        transform = transforms.Compose([
            transforms.ToTensor(),
            transforms.Normalize(mean=[0.5, 0.5, 0.5], std=[0.5, 0.5, 0.5])
        ])
        img_tensor = transform(self.image).unsqueeze(0) # batch dimension -> img-count

        _, _, height, width = img_tensor.shape # extract dimensions
        return img_tensor, height, width
    
    def pipeline(self):
        self.resize()
        self.remove_transparency()
        self.force_black_white()
        self.denoise()

    def save_image_debug(self, path="processed_image.png"):
        self.image.save(path)