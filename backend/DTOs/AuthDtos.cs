namespace UpiFraudApi.DTOs;

public record AuthRequest(string Email, string Password);

public record AuthResponse(string Token, string Email, string Role);
