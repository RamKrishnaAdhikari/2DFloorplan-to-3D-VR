FROM ubuntu:24.04

ENV DEBIAN_FRONTEND=noninteractive

RUN apt-get update && apt-get upgrade -y && apt-get install -y \
    build-essential \
    python3 \
    python3-pip \
    python-is-python3 \
    libgl1 \
    libglib2.0-0 \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app
RUN mkdir -p models
COPY requirements.txt .
RUN pip install --no-cache-dir --break-system-packages -r requirements.txt
RUN pip install gdown --no-cache-dir --break-system-packages
RUN gdown 1gRB7ez1e4H7a9Y09lLqRuna0luZO5VRK --output models/weights.pkl # model from gdrive
COPY main.py process_floorplan.py image_preprocessing.py ./
COPY floortrans/ ./floortrans
COPY static/ ./static

CMD ["python3", "main.py"]