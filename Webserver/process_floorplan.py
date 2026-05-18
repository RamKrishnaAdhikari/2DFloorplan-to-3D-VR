import torch
import numpy as np
from PIL import Image
from torchvision import transforms
import argparse
import sys
import json
import os

from floortrans.models import get_model
from floortrans.post_prosessing import split_prediction, get_polygons

WEIGHTS_PATH = 'models/weights.pkl'

def load_model():
    """Initialises model and loads trained weights"""
    from floortrans.models import get_model
    
    model = get_model('hg_furukawa_original', 51)
    n_classes = 44
    split = [21, 12, 11]
    model.conv4_ = torch.nn.Conv2d(256, n_classes, bias=True, kernel_size=1)
    model.upsample = torch.nn.ConvTranspose2d(n_classes, n_classes, kernel_size=4, stride=4)
    
    checkpoint = torch.load(WEIGHTS_PATH, map_location=torch.device('cpu'), weights_only=True)
    
    model.load_state_dict(checkpoint['model_state'])
    model.eval()
    
    return model, split

def predict_and_extract(image_path, model, split, max_size=800):
    image = Image.open(image_path).convert('RGB')

    image.thumbnail((max_size, max_size), Image.Resampling.LANCZOS)
    width, height = image.size
    print(f"  -> Scaled image to {width}x{height} for prediction...")
    
    # transform to tensor
    transform = transforms.Compose([
        transforms.ToTensor(),
    ])
    img_tensor = transform(image).unsqueeze(0) # batch dimension -> img-count
    
    with torch.no_grad():
        output = model(img_tensor)
        
    # split to heatmaps, rooms and icons
    from floortrans.post_prosessing import split_prediction, get_polygons
    predictions = split_prediction(output, (height, width), split)
    
    threshold = 0.5
    all_opening_types = [1, 2] # 1 = Windows, 2 = Doors
    
    polygons, types, room_polygons, room_types = get_polygons(predictions, threshold, all_opening_types)
    
    return polygons, types

def export_to_json(polygons, types, filename):
    items = []
    icon_dict = {1: "window", 2: "door"}
    
    for poly, obj_type in zip(polygons, types):
        coords = []
        for pt in poly:
            coords.append(int(pt[0]))
            coords.append(int(pt[1]))
            
        name = "wall"
        if obj_type['type'] == 'icon':
            cls_id = obj_type['class']
            if cls_id in icon_dict:
                name = icon_dict[cls_id]
                
        items.append({
            "type": name,
            "points": coords
        })
        
    with open(filename, 'w') as f:
        json.dump({"items": items}, f, indent=4)
    print(f"\nSuccess: Data saved to '{filename}'.")

if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument('image_path', type=str, help='Path to floorplan image')
    parser.add_argument('output_path', type=str, help='Path to save output JSON')
    
    args = parser.parse_args()
    
    print(f"Loading model...")
    try:
        model, split = load_model()
    except Exception as e:
        print(f"Error loading model: {e}")
        sys.exit(1)
        
    print(f"Processing image: {args.image_path}")
    try:
        polygons, types = predict_and_extract(args.image_path, model, split)
        export_to_json(polygons, types, args.output_path)
        print(f"Successfully processed. {len(polygons)} objects detected.")
    except Exception as e:
        print(f"Error during image processing: {e}")
        sys.exit(1)

