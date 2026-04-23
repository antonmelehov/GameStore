using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Gamestore.Application.Abstractions.Services;
using Gamestore.Application.Features.Notifications.Dto;
using Gamestore.Domain.Entities;
using Gamestore.Infrastructure.Options;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Gamestore.Infrastructure.Services.Notifications;

public sealed class EmailNotificationProcessorHostedService(
    ServiceBusClient client,
    IOptions<ServiceBusEmailOptions> options,
    IEmailNotificationSender emailSender,
    ILogger<EmailNotificationProcessorHostedService> logger) : IHostedService, IAsyncDisposable
{
    private readonly ServiceBusClient _client = client;
    private readonly ServiceBusEmailOptions _options = options.Value;
    private readonly IEmailNotificationSender _emailSender = emailSender;
    private readonly ILogger<EmailNotificationProcessorHostedService> _logger = logger;

    private ServiceBusProcessor? _processor;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_options.QueueName))
        {
            throw new InvalidOperationException("Service Bus queue name is not configured.");
        }

        _processor = _client.CreateProcessor(
            _options.QueueName,
            new ServiceBusProcessorOptions
            {
                AutoCompleteMessages = false,
                MaxConcurrentCalls = 1,
            });

        _processor.ProcessMessageAsync += ProcessMessageAsync;
        _processor.ProcessErrorAsync += ProcessErrorAsync;

        await _processor.StartProcessingAsync(cancellationToken);

        _logger.LogInformation(
            "Email notification processor started for queue {QueueName}.",
            _options.QueueName);
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_processor is null)
        {
            return;
        }

        await _processor.StopProcessingAsync(cancellationToken);

        _logger.LogInformation(
            "Email notification processor stopped for queue {QueueName}.",
            _options.QueueName);
    }

    public async ValueTask DisposeAsync()
    {
        if (_processor is not null)
        {
            _processor.ProcessMessageAsync -= ProcessMessageAsync;
            _processor.ProcessErrorAsync -= ProcessErrorAsync;
            await _processor.DisposeAsync();
        }
    }

    private async Task ProcessMessageAsync(ProcessMessageEventArgs args)
    {
        var rawBody = args.Message.Body.ToString();

        EmailNotificationMessage? message;

        try
        {
            message = JsonSerializer.Deserialize<EmailNotificationMessage>(rawBody, JsonOptions);
        }
        catch (JsonException ex)
        {
            _logger.LogError(
                ex,
                "Failed to deserialize email notification message. MessageId={MessageId}. Dead-lettering message.",
                args.Message.MessageId);

            await args.DeadLetterMessageAsync(
                args.Message,
                deadLetterReason: "InvalidPayload",
                deadLetterErrorDescription: "Message body could not be deserialized to EmailNotificationMessage.",
                cancellationToken: args.CancellationToken);

            return;
        }

        if (!IsValid(message))
        {
            _logger.LogWarning(
                "Email notification message is invalid. MessageId={MessageId}. Dead-lettering message.",
                args.Message.MessageId);

            await args.DeadLetterMessageAsync(
                args.Message,
                deadLetterReason: "InvalidMessage",
                deadLetterErrorDescription: "Email notification message is missing required fields.",
                cancellationToken: args.CancellationToken);

            return;
        }

        var user = new AppUser
        {
            Id = message!.UserId,
            Email = message.Email,
            DisplayName = message.DisplayName,
        };

        var order = new Order
        {
            Id = message.OrderId,
            Status = message.OrderStatus,
            Date = message.OccurredAtUtc,
        };

        try
        {
            await _emailSender.SendOrderStatusChangedAsync(user, order, args.CancellationToken);

            await args.CompleteMessageAsync(args.Message, args.CancellationToken);

            _logger.LogInformation(
                "Email notification message processed successfully. MessageId={MessageId}. UserId={UserId}. OrderId={OrderId}.",
                args.Message.MessageId,
                message.UserId,
                message.OrderId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to process email notification message. MessageId={MessageId}. UserId={UserId}. OrderId={OrderId}. Abandoning message.",
                args.Message.MessageId,
                message.UserId,
                message.OrderId);

            await args.AbandonMessageAsync(args.Message, cancellationToken: args.CancellationToken);
        }
    }

    private Task ProcessErrorAsync(ProcessErrorEventArgs args)
    {
        _logger.LogError(
            args.Exception,
            "Service Bus processor error. ErrorSource={ErrorSource}. EntityPath={EntityPath}. FullyQualifiedNamespace={FullyQualifiedNamespace}.",
            args.ErrorSource,
            args.EntityPath,
            args.FullyQualifiedNamespace);

        return Task.CompletedTask;
    }

    private static bool IsValid(EmailNotificationMessage? message)
    {
        return message is not null &&
               message.UserId != Guid.Empty &&
               !string.IsNullOrWhiteSpace(message.Email) &&
               message.OrderId != Guid.Empty;
    }
}