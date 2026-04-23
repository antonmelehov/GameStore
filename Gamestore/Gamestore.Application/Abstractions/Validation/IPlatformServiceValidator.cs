using Gamestore.Application.Features.Platforms.Dto;

namespace Gamestore.Application.Abstractions.Validation;

public interface IPlatformServiceValidator : IServicesValidator
{
    Task ValidateCreatePlatformRequestAsync(CreatePlatformRequest request, CancellationToken ct = default);

    Task ValidateUpdatePlatformRequestAsync(UpdatePlatformRequest request, CancellationToken ct = default);

    Task EnsurePlatformHasNoGamesAsync(Guid id, CancellationToken ct = default);
}