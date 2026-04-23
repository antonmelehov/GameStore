namespace Gamestore.Infrastructure.Options;

public sealed class ServiceBusEmailOptions
{
    public const string SectionName = "ServiceBusEmail";

    public string ConnectionString { get; set; } = string.Empty;

    public string QueueName { get; set; } = string.Empty;
}