using Azure.Storage.Blobs;
using Gamestore.Application.Abstractions.Integration;
using Gamestore.Application.Abstractions.Migrations;
using Gamestore.Application.Abstractions.Persistence;
using Gamestore.Application.Abstractions.Persistence.Repositories;
using Gamestore.Application.Abstractions.Security;
using Gamestore.Application.Abstractions.Services;
using Gamestore.Application.Abstractions.Statistics;
using Gamestore.Application.Abstractions.Storage;
using Gamestore.Application.Features.Payments;
using Gamestore.Infrastructure.Integration.Auth;
using Gamestore.Infrastructure.Mongo;
using Gamestore.Infrastructure.Options;
using Gamestore.Infrastructure.Persistence;
using Gamestore.Infrastructure.Persistence.Mongo.Indexes;
using Gamestore.Infrastructure.Persistence.Mongo.Migrations;
using Gamestore.Infrastructure.Persistence.Mongo.Repositories;
using Gamestore.Infrastructure.Persistence.Repositories;
using Gamestore.Infrastructure.Persistence.Repositories.Auth;
using Gamestore.Infrastructure.Persistence.Repositories.Notifications;
using Gamestore.Infrastructure.Security;
using Gamestore.Infrastructure.Services;
using Gamestore.Infrastructure.Services.Notifications;
using Gamestore.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Azure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Gamestore.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(opt =>
            opt.UseSqlServer(configuration.GetConnectionString("Default")));

        services.AddOptions<MongoOptions>()
            .Bind(configuration.GetSection(MongoOptions.SectionName))
            .Validate(
                o =>
                    !string.IsNullOrWhiteSpace(o.ConnectionString) &&
                    !string.IsNullOrWhiteSpace(o.DatabaseName) &&
                    !string.IsNullOrWhiteSpace(o.CommentsCollectionName),
                "Mongo options are not configured correctly (Mongo:ConnectionString, Mongo:DatabaseName, Mongo:CommentsCollectionName).")
            .ValidateOnStart();

        services.AddOptions<AuthServiceOptions>()
            .Bind(configuration.GetSection(AuthServiceOptions.SectionName))
            .Validate(o => !string.IsNullOrWhiteSpace(o.BaseUrl), "AuthService:BaseUrl is not configured.")
            .ValidateOnStart();

        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(
                o =>
                    !string.IsNullOrWhiteSpace(o.Issuer) &&
                    !string.IsNullOrWhiteSpace(o.Audience) &&
                    !string.IsNullOrWhiteSpace(o.SigningKey),
                "Jwt options are not configured correctly (Jwt:Issuer, Jwt:Audience, Jwt:SigningKey).")
            .ValidateOnStart();

        services.AddOptions<EmailOptions>()
            .Bind(configuration.GetSection(EmailOptions.SectionName))
            .Validate(
                o =>
                    !string.IsNullOrWhiteSpace(o.Host) &&
                    o.Port > 0 &&
                    !string.IsNullOrWhiteSpace(o.FromEmail) &&
                    (string.IsNullOrWhiteSpace(o.UserName) || !string.IsNullOrWhiteSpace(o.Password)),
                "Email options are not configured correctly (Email:Host, Email:Port, Email:FromEmail, and Password is required when UserName is set).")
            .ValidateOnStart();

        services.AddOptions<ServiceBusEmailOptions>()
            .Bind(configuration.GetSection(ServiceBusEmailOptions.SectionName))
            .Validate(
                o =>
                    !string.IsNullOrWhiteSpace(o.ConnectionString) &&
                    !string.IsNullOrWhiteSpace(o.QueueName),
                "ServiceBusEmail options are not configured correctly (ServiceBusEmail:ConnectionString, ServiceBusEmail:QueueName).")
            .ValidateOnStart();

        services.AddHttpClient<IAuthServiceClient, AuthServiceClient>((sp, client) =>
        {
            var opt = sp.GetRequiredService<IOptions<AuthServiceOptions>>().Value;
            client.BaseAddress = new Uri(opt.BaseUrl);
        });

        MongoSerialization.Configure();

        services.AddSingleton<IMongoClient>(sp =>
        {
            var options = sp.GetRequiredService<IOptions<MongoOptions>>().Value;
            return new MongoClient(options.ConnectionString);
        });

        services.AddSingleton(sp =>
        {
            var options = sp.GetRequiredService<IOptions<MongoOptions>>().Value;
            var client = sp.GetRequiredService<IMongoClient>();
            return client.GetDatabase(options.DatabaseName);
        });

        services.AddSingleton<CommentsIndexesInitializer>();

        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

        services.Configure<AzureBlobOptions>(configuration.GetSection(AzureBlobOptions.SectionName));

        var azureBlobConnString = configuration
            .GetSection(AzureBlobOptions.SectionName)
            .GetValue<string>(nameof(AzureBlobOptions.ConnectionString));

        if (!string.IsNullOrWhiteSpace(azureBlobConnString))
        {
            services.AddAzureClients(builder =>
            {
                builder.AddBlobServiceClient(azureBlobConnString);
            });
        }
        else
        {
            services.AddSingleton<BlobServiceClient>(_ =>
                throw new InvalidOperationException(
                    $"Azure Blob Storage is not configured. Set '{AzureBlobOptions.SectionName}:{nameof(AzureBlobOptions.ConnectionString)}'."));
        }

        services.AddAzureClients(builder =>
        {
            var serviceBusOptions = configuration
                .GetSection(ServiceBusEmailOptions.SectionName)
                .Get<ServiceBusEmailOptions>()
                ?? throw new InvalidOperationException("ServiceBusEmail options are not configured.");

            if (string.IsNullOrWhiteSpace(serviceBusOptions.ConnectionString))
            {
                throw new InvalidOperationException(
                    $"Azure Service Bus emulator is not configured. Set '{ServiceBusEmailOptions.SectionName}:{nameof(ServiceBusEmailOptions.ConnectionString)}'.");
            }

            builder.AddServiceBusClient(serviceBusOptions.ConnectionString);
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IGameRepository, GameRepository>();
        services.AddScoped<IGenreRepository, GenreRepository>();
        services.AddScoped<IPlatformRepository, PlatformRepository>();
        services.AddScoped<IPublisherRepository, PublisherRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<ICommentRepository, MongoCommentRepository>();
        services.AddScoped<IUserBanRepository, UserBanRepository>();
        services.AddScoped<ICommentsMigrationService, CommentsMigrationService>();
        services.AddScoped<IAppUserRepository, AppUserRepository>();
        services.AddScoped<IUserNotificationMethodRepository, UserNotificationMethodRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IUserRoleRepository, UserRoleRepository>();
        services.AddScoped<IAccessRightRepository, AccessRightRepository>();
        services.AddScoped<IRoleAccessRightRepository, RoleAccessRightRepository>();
        services.AddSingleton<IEmailNotificationSender, SmtpEmailNotificationSender>();
        services.AddSingleton<IGameImageStorage, AzureBlobGameImageStorage>();
        services.AddScoped<ISmsNotificationSender, FakeSmsNotificationSender>();
        services.AddScoped<IPushNotificationSender, FakePushNotificationSender>();
        services.AddSingleton<IEmailNotificationPublisher, ServiceBusEmailNotificationPublisher>();
        services.AddHostedService<EmailNotificationProcessorHostedService>();

        services.AddMemoryCache();
        services.AddScoped<IGameStatisticsService, GameStatisticsService>();

        services.AddHttpClient<IPaymentGatewayClient, PaymentGatewayClient>((sp, client) =>
        {
            var options = sp.GetRequiredService<IOptions<PaymentOptions>>().Value;

            if (string.IsNullOrWhiteSpace(options.MicroserviceBaseUrl))
            {
                throw new InvalidOperationException("Payment microservice base URL is not configured.");
            }

            client.BaseAddress = new Uri(options.MicroserviceBaseUrl);
        });

        return services;
    }
}
