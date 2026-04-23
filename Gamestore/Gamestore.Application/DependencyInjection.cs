using System.Reflection;
using FluentValidation;
using Gamestore.Application.Abstractions.Auth;
using Gamestore.Application.Abstractions.Images;
using Gamestore.Application.Abstractions.Services;
using Gamestore.Application.Abstractions.Validation;
using Gamestore.Application.Features.Comments;
using Gamestore.Application.Features.Comments.Validation;
using Gamestore.Application.Features.Games;
using Gamestore.Application.Features.Games.Images;
using Gamestore.Application.Features.Games.Validation;
using Gamestore.Application.Features.Genres;
using Gamestore.Application.Features.Genres.Validation;
using Gamestore.Application.Features.Notifications;
using Gamestore.Application.Features.Orders;
using Gamestore.Application.Features.Orders.Validation;
using Gamestore.Application.Features.Payments;
using Gamestore.Application.Features.Platforms;
using Gamestore.Application.Features.Platforms.Validation;
using Gamestore.Application.Features.Publishers;
using Gamestore.Application.Features.Publishers.Validation;
using Gamestore.Application.Features.Roles;
using Gamestore.Application.Features.Roles.Validation;
using Gamestore.Application.Features.Users;
using Gamestore.Application.Features.Users.Access;
using Gamestore.Application.Features.Users.Auth;
using Gamestore.Application.Features.Users.Validation;
using Microsoft.Extensions.DependencyInjection;

namespace Gamestore.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.AddAutoMapper(_ => { }, Assembly.GetExecutingAssembly());

        services.AddScoped<IGameService, GameService>();
        services.AddScoped<IGenreService, GenreService>();
        services.AddScoped<IPlatformService, PlatformService>();
        services.AddScoped<IPublisherService, PublisherService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<ICommentService, CommentService>();
        services.AddScoped<IGameOptionsService, GameOptionsService>();
        services.AddScoped<IUserAuthService, UserAuthService>();
        services.AddScoped<IUserAuthSnapshotService, UserAuthSnapshotService>();
        services.AddScoped<IUserManagementService, UserManagementService>();
        services.AddScoped<IRoleManagementService, RoleManagementService>();
        services.AddScoped<IPageAccessService, PageAccessService>();
        services.AddScoped<INotificationPreferenceService, NotificationPreferenceService>();
        services.AddScoped<IOrderNotificationService, OrderNotificationService>();
        services.AddScoped<IDataUriImageDecoder, DataUriImageDecoder>();

        services.AddScoped<IGameServiceValidator, GameServiceValidator>();
        services.AddScoped<IGenreServiceValidator, GenreServiceValidator>();
        services.AddScoped<IPlatformServiceValidator, PlatformServiceValidator>();
        services.AddScoped<IPublisherServiceValidator, PublisherServiceValidator>();
        services.AddScoped<IOrderServiceValidator, OrderServiceValidator>();
        services.AddScoped<ICommentServiceValidator, CommentServiceValidator>();
        services.AddScoped<IUserManagementServiceValidator, UserManagementServiceValidator>();
        services.AddScoped<IRoleManagementServiceValidator, RoleManagementServiceValidator>();

        return services;
    }
}