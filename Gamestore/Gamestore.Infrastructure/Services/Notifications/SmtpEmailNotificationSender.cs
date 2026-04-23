using System.Net;
using System.Net.Mail;
using Gamestore.Application.Abstractions.Services;
using Gamestore.Domain.Entities;
using Gamestore.Infrastructure.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Gamestore.Infrastructure.Services.Notifications;

public sealed class SmtpEmailNotificationSender(
    IOptions<EmailOptions> options,
    ILogger<SmtpEmailNotificationSender> logger) : IEmailNotificationSender
{
    private readonly EmailOptions _options = options.Value;
    private readonly ILogger<SmtpEmailNotificationSender> _logger = logger;

    public async Task SendOrderStatusChangedAsync(AppUser user, Order order, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentNullException.ThrowIfNull(order);

        if (string.IsNullOrWhiteSpace(user.Email))
        {
            throw new InvalidOperationException($"User '{user.Id}' does not have an email address.");
        }

        using var message = new MailMessage
        {
            From = CreateFromAddress(),
            Subject = BuildSubject(order),
            Body = BuildBody(user, order),
            IsBodyHtml = false,
        };

        message.To.Add(user.Email);

        using var client = new SmtpClient(_options.Host, _options.Port)
        {
            EnableSsl = _options.EnableSsl,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            UseDefaultCredentials = false,
            Credentials = BuildCredentials(),
        };

        await client.SendMailAsync(message, ct);

        _logger.LogInformation(
            "Email notification sent to {Email} for order {OrderId} with status {OrderStatus}.",
            user.Email,
            order.Id,
            order.Status);
    }

    private MailAddress CreateFromAddress()
    {
        return string.IsNullOrWhiteSpace(_options.FromName)
            ? new MailAddress(_options.FromEmail)
            : new MailAddress(_options.FromEmail, _options.FromName);
    }

    private NetworkCredential? BuildCredentials()
    {
        if (string.IsNullOrWhiteSpace(_options.UserName))
        {
            return CredentialCache.DefaultNetworkCredentials;
        }

        return new NetworkCredential(_options.UserName, _options.Password);
    }

    private static string BuildSubject(Order order)
        => $"GameStore order {order.Id} status changed to {order.Status}";

    private static string BuildBody(AppUser user, Order order)
    {
        var displayName = string.IsNullOrWhiteSpace(user.DisplayName)
            ? user.Email
            : user.DisplayName;

        return $@"Hello, {displayName}!

Your order status has changed.

Order ID: {order.Id}
New status: {order.Status}
Updated at (UTC): {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}

Regards,
GameStore";
    }
}