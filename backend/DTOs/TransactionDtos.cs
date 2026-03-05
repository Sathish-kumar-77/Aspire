namespace UpiFraudApi.DTOs;

public record TransactionRequest(
    string UpiId,
    decimal Amount,
    string Note,
    string DeviceId,
    string City
);

public record TransactionResponse(
    Guid Id,
    string UpiId,
    decimal Amount,
    string Note,
    string Decision,
    double Probability,
    string[] Reasons,
    DateTime CreatedAt
);

public record MlRequest(
    float Amount,
    float Hour,
    float DeviceRisk,
    float LocationRisk,
    float VelocityRisk,
    float NoteLength
);

public record MlResponse(
    [property: System.Text.Json.Serialization.JsonPropertyName("fraud_probability")] double FraudProbability,
    [property: System.Text.Json.Serialization.JsonPropertyName("is_fraud")] bool IsFraud
);
