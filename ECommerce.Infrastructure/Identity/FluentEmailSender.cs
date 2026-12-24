using ECommerce.Domain.Shared;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Common.Settings;
using FluentEmail.Core;
using FluentEmail.Smtp;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

namespace ECommerce.Infrastructure.Identity;

public sealed class FluentEmailSender(
    IOptions<EmailSettings> options,
    ILogger<FluentEmailSender> logger) : IEmailSender
{
    public async Task<Result> SendAsync(
        string toEmail,
        string subject,
        string body,
        CancellationToken cancellationToken = default)
    {
        var settings = options.Value;

        using var client = new SmtpClient(settings.Host, settings.Port)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(settings.Username, settings.Password)
        };

        var email = new Email(settings.FromEmail, settings.FromName)
        {
            Sender = new SmtpSender(client)
        };

        try
        {
            var response = await email.To(toEmail).Subject(subject).Body(body).SendAsync(cancellationToken);
            if (response.Successful)
                return Result.Success();

            logger.LogError("Email failed: {Errors}", string.Join(", ", response.ErrorMessages));
        }
        catch (SmtpException ex)
        {
            logger.LogError(ex, "SMTP error while sending email.");
        }

        return Result.Failure(Error.Failure("Email.SendFailed", "Could not send the email."));
    }
}
