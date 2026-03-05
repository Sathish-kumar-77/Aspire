from pathlib import Path

import joblib
import numpy as np
import pandas as pd
from imblearn.over_sampling import SMOTE
from sklearn.model_selection import train_test_split
from sklearn.preprocessing import StandardScaler
from xgboost import XGBClassifier

ARTIFACT_DIR = Path(__file__).parent / "artifacts"
ARTIFACT_DIR.mkdir(exist_ok=True)

FEATURE_COLUMNS = [
    "amount",
    "hour",
    "deviceRisk",
    "locationRisk",
    "velocityRisk",
    "noteLength"
]


def load_or_generate_data() -> pd.DataFrame:
    csv_path = Path(__file__).parent / "creditcard.csv"
    if csv_path.exists():
        df = pd.read_csv(csv_path)
        if "Class" not in df.columns:
            raise ValueError("creditcard.csv must include Class label column.")
        df = df.rename(columns={"Amount": "amount"})
        df["hour"] = np.random.randint(0, 24, len(df))
        df["deviceRisk"] = np.random.binomial(1, 0.1, len(df))
        df["locationRisk"] = np.random.binomial(1, 0.08, len(df))
        df["velocityRisk"] = np.random.rand(len(df))
        df["noteLength"] = np.random.randint(0, 40, len(df))
        df["label"] = df["Class"]
        return df

    rng = np.random.default_rng(42)
    rows = 6000
    amount = rng.gamma(shape=2.0, scale=1500, size=rows)
    hour = rng.integers(0, 24, size=rows)
    device_risk = rng.binomial(1, 0.12, size=rows)
    location_risk = rng.binomial(1, 0.1, size=rows)
    velocity_risk = rng.random(size=rows)
    note_length = rng.integers(0, 40, size=rows)

    risk_score = (
        0.00008 * amount
        + 0.25 * device_risk
        + 0.25 * location_risk
        + 0.3 * velocity_risk
        + 0.01 * note_length
        + 0.02 * ((hour >= 0) & (hour <= 5)).astype(float)
    )
    probability = 1 / (1 + np.exp(-risk_score))
    labels = (probability > 0.7).astype(int)

    return pd.DataFrame({
        "amount": amount,
        "hour": hour,
        "deviceRisk": device_risk,
        "locationRisk": location_risk,
        "velocityRisk": velocity_risk,
        "noteLength": note_length,
        "label": labels
    })


def main() -> None:
    df = load_or_generate_data()
    X = df[FEATURE_COLUMNS]
    y = df["label"]

    X_train, X_test, y_train, y_test = train_test_split(
        X, y, test_size=0.2, random_state=42, stratify=y
    )

    smote = SMOTE(random_state=42)
    X_resampled, y_resampled = smote.fit_resample(X_train, y_train)

    scaler = StandardScaler()
    X_scaled = scaler.fit_transform(X_resampled)

    model = XGBClassifier(
        n_estimators=200,
        max_depth=4,
        learning_rate=0.1,
        subsample=0.9,
        colsample_bytree=0.9,
        eval_metric="logloss",
        random_state=42
    )
    model.fit(X_scaled, y_resampled)

    joblib.dump(model, ARTIFACT_DIR / "model.pkl")
    joblib.dump(scaler, ARTIFACT_DIR / "scaler.pkl")
    joblib.dump(FEATURE_COLUMNS, ARTIFACT_DIR / "feature_columns.pkl")


if __name__ == "__main__":
    main()
