using System.Net.Http.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UpiFraudApi.Data;
using UpiFraudApi.DTOs;
using UpiFraudApi.Models;
using UpiFraudApi.Services;

namespace UpiFraudApi.Controllers;

[ApiController]
[Route("api/transactions")]
[Authorize]
public class TransactionsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly EmailService _emailService;

    public TransactionsController(
        AppDbContext db,
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        EmailService emailService)
    {
        _db = db;
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        _emailService = emailService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TransactionResponse>>> GetHistory()
    {
        var userId = GetUserId();
        var transactions = await _db.Transactions
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        var response = transactions.Select(t => new TransactionResponse(
            t.Id,
            t.UpiId,
            t.Amount,
            t.Note,
            t.IsFraud ? "Fraud" : "Safe",
            t.FraudProbability,
            t.Reasons.Split("|", StringSplitOptions.RemoveEmptyEntries),
            t.CreatedAt
        ));

        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<TransactionResponse>> Create(TransactionRequest request)
    {
        var userId = GetUserId();
        var user = await _db.Users.FindAsync(userId);
        if (user == null)
        {
            return Unauthorized();
        }

        var now = DateTime.UtcNow;
        var hour = now.Hour;

        var deviceSeen = await _db.Transactions.AnyAsync(t => t.UserId == userId && t.DeviceId == request.DeviceId);
        var locationSeen = await _db.Transactions.AnyAsync(t => t.UserId == userId && t.City == request.City);

        var recentCount = await _db.Transactions.CountAsync(t =>
            t.UserId == userId && t.CreatedAt >= now.AddMinutes(-10));

        var velocityRisk = Math.Min(recentCount / 5f, 1f);
        var deviceRisk = deviceSeen ? 0f : 1f;
        var locationRisk = locationSeen ? 0f : 1f;
        var noteLength = string.IsNullOrWhiteSpace(request.Note) ? 0f : request.Note.Length;

        var mlRequest = new MlRequest(
            (float)request.Amount,
            hour,
            deviceRisk,
            locationRisk,
            velocityRisk,
            noteLength
        );

        var client = _httpClientFactory.CreateClient();
        var mlBase = _configuration.GetSection("MlService").GetValue<string>("BaseUrl") ?? string.Empty;
        var mlResponse = await client.PostAsJsonAsync($"{mlBase}/predict", mlRequest);
        if (!mlResponse.IsSuccessStatusCode)
        {
            return StatusCode(502, new { message = "ML service unavailable." });
        }

        var prediction = await mlResponse.Content.ReadFromJsonAsync<MlResponse>();
        if (prediction == null)
        {
            return StatusCode(502, new { message = "Invalid ML response." });
        }

        var reasons = BuildReasons(deviceRisk, locationRisk, velocityRisk, request.Amount, prediction.FraudProbability);

        var record = new TransactionRecord
        {
            UserId = userId,
            UpiId = request.UpiId,
            Amount = request.Amount,
            Note = request.Note,
            City = request.City,
            DeviceId = request.DeviceId,
            IsFraud = prediction.IsFraud,
            FraudProbability = prediction.FraudProbability,
            Reasons = string.Join("|", reasons),
            CreatedAt = now
        };

        _db.Transactions.Add(record);
        await _db.SaveChangesAsync();

        if (record.IsFraud)
        {
            _emailService.SendFraudAlert(
                user.Email,
                "UPI Fraud Alert",
                $"We detected a potentially fraudulent transaction of ₹{record.Amount} to {record.UpiId}."
            );
        }

        var response = new TransactionResponse(
            record.Id,
            record.UpiId,
            record.Amount,
            record.Note,
            record.IsFraud ? "Fraud" : "Safe",
            record.FraudProbability,
            reasons.ToArray(),
            record.CreatedAt
        );

        return Ok(response);
    }

    private Guid GetUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(ClaimTypes.Name) ?? string.Empty;
        var jwtSub = User.FindFirstValue("sub") ?? string.Empty;
        return Guid.Parse(string.IsNullOrEmpty(sub) ? jwtSub : sub);
    }

    private static List<string> BuildReasons(float deviceRisk, float locationRisk, float velocityRisk, decimal amount, double probability)
    {
        var reasons = new List<string>();
        if (deviceRisk >= 1f)
        {
            reasons.Add("New device detected");
        }
        if (locationRisk >= 1f)
        {
            reasons.Add("New location detected");
        }
        if (velocityRisk > 0.4f)
        {
            reasons.Add("High transaction velocity");
        }
        if (amount > 20000)
        {
            reasons.Add("High amount for UPI transfer");
        }
        if (probability > 0.7)
        {
            reasons.Add("Model confidence is high");
        }
        if (reasons.Count == 0)
        {
            reasons.Add("Normal transaction pattern");
        }
        return reasons;
    }
}
