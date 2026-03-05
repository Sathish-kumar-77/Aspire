using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

namespace UpiFraudApi.Services;

public class EmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public void SendFraudAlert(string toEmail, string subject, string body)
    {
        var smtpSection = _configuration.GetSection("Smtp");
        var host = smtpSection.GetValue<string>("Host") ?? string.Empty;
        var port = smtpSection.GetValue<int>("Port");
        var username = smtpSection.GetValue<string>("Username") ?? string.Empty;
        var password = smtpSection.GetValue<string>("Password") ?? string.Empty;
        var from = smtpSection.GetValue<string>("From") ?? username;

        using var client = new SmtpClient(host, port)
        {
            Credentials = new NetworkCredential(username, password),
            EnableSsl = true
        };

        var mail = new MailMessage(from, toEmail, subject, body);
        client.Send(mail);
    }
}
