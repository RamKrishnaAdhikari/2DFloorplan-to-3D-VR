import torch
import numpy as np
from PIL import Image
from torchvision import transforms
import argparse
import sys
import json
import os
from image_preprocessing import imagePreprocess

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

def predict_and_extract(image_path, model, split, max_size=800, unique_rooms=False):
    image = Image.open(image_path)

    preprocessor = imagePreprocess(image)
    preprocessor.resize()
    preprocessor.remove_transparency()
    preprocessor.force_black_white()
    preprocessor.denoise()
    img_tensor, height, width = preprocessor.get_processed_tensor()
    with torch.no_grad():
        output = model(img_tensor)
        
    # split to heatmaps, rooms and icons
    from floortrans.post_prosessing import split_prediction, get_polygons
    predictions = split_prediction(output, (height, width), split)
    
    threshold = 0.5
    all_opening_types = [1, 2] # 1 = Windows, 2 = Doors
    
    polygons, types, room_polygons, room_types = get_polygons(predictions, threshold, all_opening_types, unique_rooms=unique_rooms)
    
    # Filter out any polygons containing NaN values
    valid_indices = [i for i, poly in enumerate(polygons) if not np.isnan(poly).any()]
    polygons = polygons[valid_indices] if len(polygons) > 0 else polygons
    types = [types[i] for i in valid_indices]
    
    return polygons, types, room_polygons, room_types

MODEL, SPLIT = load_model()

ICON_DICT = {
    1: "window", 
    2: "door",
    3: "closet",
    4: "electrical_appliance",
    5: "toilet",
    6: "sink",
    7: "saunabench",
    8: "fireplace",
    9: "bathtub",
    10: "chimney"
}
    
ROOM_DICT = {
    1: "outdoor",
    2: "wall",
    3: "kitchen",
    4: "living_room",
    5: "bedroom",
    6: "bath",
    7: "entry",
    8: "railing",
    9: "storage",
    10: "garage",
    11: "room"
}

def build_json_dict(polygons, types, room_polygons, room_types, filename):
    items = []
    for poly, obj_type in zip(polygons, types):
        try:
            # Final safety check for NaN
            if np.isnan(poly).any():
                continue
                
            minX = int(np.min(poly[:, 0]))
            minY = int(np.min(poly[:, 1]))
            maxX = int(np.max(poly[:, 0]))
            maxY = int(np.max(poly[:, 1]))
            
            item_type = "wall"
            subtype = "exterior"
            
            if obj_type['type'] == 'icon':
                cls_id = obj_type['class']
                mapped_name = ICON_DICT.get(cls_id, "unknown")
                
                if mapped_name == "window":
                    item_type = "window"
                    subtype = "standard"
                elif mapped_name == "door":
                    item_type = "door"
                    subtype = "interior_door"
                else:
                    item_type = "fixed_furniture"
                    subtype = mapped_name
                    if subtype == "sink":
                        subtype = "kitchen_sink"
            elif obj_type['type'] == 'wall':
                if obj_type.get('class') == 8:
                    item_type = "railing"
                    subtype = "standard"
                else:
                    item_type = "wall"
                    subtype = "exterior"
                    
            items.append({
                "type": item_type,
                "subtype": subtype,
                "minX": minX,
                "minY": minY,
                "maxX": maxX,
                "maxY": maxY
            })
        except (ValueError, OverflowError):
            continue
        
    rooms = []
    for room_poly, room_type_info in zip(room_polygons, room_types):
        try:
            bounds = room_poly.bounds
            # Check for NaN in bounds
            if any(np.isnan(b) for b in bounds):
                continue
                
            cls_id = room_type_info['class']
            room_name = ROOM_DICT.get(cls_id, "room")
            
            rooms.append({
                "room_type": room_name,
                "minX": int(bounds[0]),
                "minY": int(bounds[1]),
                "maxX": int(bounds[2]),
                "maxY": int(bounds[3])
            })
        except (ValueError, OverflowError):
            continue

    return {"items": items, "rooms": rooms}

def run_processing(image_path, max_size=800, unique_rooms=False):
    image = Image.open(image_path)

    # Preprocessing
    preprocessor = imagePreprocess(image)
    preprocessor.resize()
    preprocessor.remove_transparency()
    preprocessor.force_black_white()
    preprocessor.denoise()
    img_tensor, height, width = preprocessor.get_processed_tensor()
    
    with torch.no_grad():
        output = MODEL(img_tensor)

    predictions = split_prediction(output, (height, width), SPLIT)
    threshold = 0.5
    all_opening_types = [1, 2] # 1 = Windows, 2 = Doors

    polygons, types, room_polygons, room_types = get_polygons(predictions, threshold, all_opening_types, unique_rooms=unique_rooms)
    
    # Filter out any polygons containing NaN values
    valid_indices = [i for i, poly in enumerate(polygons) if not np.isnan(poly).any()]
    polygons = polygons[valid_indices] if len(polygons) > 0 else polygons
    types = [types[i] for i in valid_indices]
    
    return build_json_dict(polygons, types, room_polygons, room_types, image_path)