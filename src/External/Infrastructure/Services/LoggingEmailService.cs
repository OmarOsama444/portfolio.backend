using Application.Abstractions;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

/// <summary>
/// Dummy email sender: writes the email to the log instead of sending it.
/// shortcut: replace with a real provider (SMTP, SendGrid, ...) behind IEmailService before going live.
/// </summary>
public class LoggingEmailService(ILogger<LoggingEmailService> logger) : IEmailService
{
    public Task SendAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("EMAIL (not sent) to {To} | subject: {Subject}\n{Body}", to, subject, body);
        return Task.CompletedTask;
    }
}
