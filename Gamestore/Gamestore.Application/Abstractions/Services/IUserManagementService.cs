using Gamestore.Application.Features.Users.Dto;

namespace Gamestore.Application.Abstractions.Services;

public interface IUserManagementService
{
    Task<List<UserResponse>> GetAllAsync(CancellationToken ct = default);

    Task<UserResponse> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<UserResponse> CreateAsync(CreateUserRequest request, CancellationToken ct = default);

    Task<UserResponse> UpdateAsync(UpdateUserRequest request, CancellationToken ct = default);

    Task DeleteAsync(Guid id, CancellationToken ct = default);

    Task<List<RoleResponse>> GetRolesAsync(Guid userId, CancellationToken ct = default);
}