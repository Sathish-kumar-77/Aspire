from pathlib import Path
from typing import List

import joblib
import numpy as np
from fastapi import FastAPI, HTTPException
from pydantic import BaseModel

ARTIFACT_DIR = Path(__file__).parent / "artifacts"
MODEL_PATH = ARTIFACT_DIR / "model.pkl"
SCALER_PATH = ARTIFACT_DIR / "scaler.pkl"
FEATURES_PATH = ARTIFACT_DIR / "feature_columns.pkl"

app = FastAPI(title="UPI Fraud Detection ML")


class PredictRequest(BaseModel):
    amount: float
    hour: float
    deviceRisk: float
    locationRisk: float
    velocityRisk: float
    noteLength: float


class PredictResponse(BaseModel):
    fraud_probability: float
    is_fraud: bool


@app.on_event("startup")
def load_artifacts() -> None:
    if not MODEL_PATH.exists() or not SCALER_PATH.exists() or not FEATURES_PATH.exists():
        raise RuntimeError("Missing ML artifacts. Run train.py to generate artifacts.")
    app.state.model = joblib.load(MODEL_PATH)
    app.state.scaler = joblib.load(SCALER_PATH)
    app.state.features = joblib.load(FEATURES_PATH)


@app.get("/health")
def health() -> dict:
    return {"status": "ok"}


@app.post("/predict", response_model=PredictResponse)
def predict(payload: PredictRequest) -> PredictResponse:
    model = app.state.model
    scaler = app.state.scaler
    features: List[str] = app.state.features

    raw = {
        "amount": payload.amount,
        "hour": payload.hour,
        "deviceRisk": payload.deviceRisk,
        "locationRisk": payload.locationRisk,
        "velocityRisk": payload.velocityRisk,
        "noteLength": payload.noteLength
    }

    try:
        row = np.array([[raw[col] for col in features]], dtype=float)
    except KeyError as exc:
        raise HTTPException(status_code=400, detail=f"Missing feature: {exc}")

    scaled = scaler.transform(row)
    probability = float(model.predict_proba(scaled)[0][1])
    return PredictResponse(fraud_probability=probability, is_fraud=probability >= 0.5)
