using Gamestore.Application.Features.Users.Dto;

namespace Gamestore.Application.Abstractions.Services;

public interface IPageAccessService
{
    Task<UserAccessResponse> CheckAsync(UserAccessRequest request, Guid? userId, CancellationToken ct = default);
}