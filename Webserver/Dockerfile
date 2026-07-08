FROM python:3.12-slim

ENV DEBIAN_FRONTEND=noninteractive
ENV PYTHONUNBUFFERED=1

WORKDIR /app

RUN apt-get update && apt-get install -y --no-install-recommends \
    build-essential \
    libgl1 \
    libglib2.0-0 \
    && rm -rf /var/lib/apt/lists/*

RUN mkdir -p models
COPY requirements.txt .
RUN pip install --no-cache-dir -r requirements.txt && \
    pip install --no-cache-dir gunicorn gdown

RUN mkdir -p models && \
    gdown 1gRB7ez1e4H7a9Y09lLqRuna0luZO5VRK --output models/weights.pkl         # model from gdrive

COPY main.py process_floorplan.py image_preprocessing.py ./
COPY floortrans/ ./floortrans
COPY static/ ./static
COPY gunicorn.conf.py ./

RUN useradd -m appuser && chown -R appuser:appuser /app
USER appuser

CMD ["gunicorn", "-c", "gunicorn.conf.py", "main:app"]