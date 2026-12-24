using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;

namespace Employee_Management_System.Services;

public class PasswordRecovery(
    PeopleStore store,
    IDataProtectionProvider protection,
    IConfiguration configuration,
    IWebHostEnvironment environment,
    ILogger<PasswordRecovery> logger)
{
    private static readonly TimeSpan LinkLifetime = TimeSpan.FromMinutes(20);
    private readonly ITimeLimitedDataProtector _protector =
        protection.CreateProtector("Northstar.PasswordRecovery.v1").ToTimeLimitedDataProtector();

    public bool IsConfigured => GetDeliverySettings() is not null;

    public async Task SendLinkAsync(string email, string resetPath, CancellationToken cancellationToken)
    {
        var settings = GetDeliverySettings();
        var account = store.FindRecoveryAccount(email);
        if (settings is null || account?.Role != "Admin") return;

        var request = new RecoveryRequest(account.Id, account.Email, account.PasswordSalt);
        var token = _protector.Protect(JsonSerializer.Serialize(request), LinkLifetime);
        var link = new UriBuilder(new Uri(settings.BaseUrl, resetPath)) { Fragment = token }.Uri;

        using var message = new MailMessage(settings.Sender, settings.Recipient)
        {
            Subject = "Northstar People password reset",
            Body = $"""
                A password reset was requested for {account.Email}.

                Open this link to set a new password. It expires in 20 minutes and can be used once.
                {link.AbsoluteUri}

                If you did not expect this request, you can ignore this email.
                """
        };
        using var smtp = new SmtpClient("smtp.gmail.com", 587)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(settings.Sender.Address, settings.AppPassword)
        };
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(10));
        try
        {
            await smtp.SendMailAsync(message, timeout.Token);
        }
        catch (SmtpException error)
        {
            logger.LogWarning("Password recovery email failed with SMTP status {Status}.", error.StatusCode);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning("Password recovery email timed out.");
        }
    }

    public bool TryReset(string token, string password)
    {
        RecoveryRequest? request;
        try
        {
            request = JsonSerializer.Deserialize<RecoveryRequest>(_protector.Unprotect(token));
        }
        catch (Exception error) when (error is CryptographicException or FormatException or JsonException)
        {
            return false;
        }

        return request is not null &&
            store.CompletePasswordRecovery(request.AccountId, request.Email, request.PasswordSalt, password);
    }

    private DeliverySettings? GetDeliverySettings()
    {
        var settings = configuration.GetSection("PasswordRecovery");
        var appPassword = settings["GmailAppPassword"]?.Replace(" ", "");
        if (string.IsNullOrWhiteSpace(appPassword) ||
            !MailAddress.TryCreate(settings["GmailAddress"], out var sender) ||
            !MailAddress.TryCreate(settings["RecoveryAddress"], out var recipient) ||
            !Uri.TryCreate(settings["BaseUrl"], UriKind.Absolute, out var baseUrl) ||
            !string.IsNullOrEmpty(baseUrl.UserInfo) ||
            !(baseUrl.Scheme == Uri.UriSchemeHttps ||
              (environment.IsDevelopment() && baseUrl.IsLoopback && baseUrl.Scheme == Uri.UriSchemeHttp)))
            return null;

        return new DeliverySettings(sender, recipient, appPassword, baseUrl);
    }

    private sealed record RecoveryRequest(int AccountId, string Email, byte[] PasswordSalt);
    private sealed record DeliverySettings(MailAddress Sender, MailAddress Recipient, string AppPassword, Uri BaseUrl);
}
