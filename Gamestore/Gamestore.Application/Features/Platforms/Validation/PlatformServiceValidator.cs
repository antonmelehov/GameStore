using Gamestore.Application.Abstractions.Persistence;
using Gamestore.Application.Abstractions.Validation;
using Gamestore.Application.Features.Platforms.Dto;

namespace Gamestore.Application.Features.Platforms.Validation;

public sealed class PlatformServiceValidator(IUnitOfWork unitOfWork) : ServicesValidator(unitOfWork), IPlatformServiceValidator
{
    private const string PlatformTypeMustBeUniqueMessage = "Platform type must be unique.";
    private const string PlatformHasGamesMessage = "Cannot delete platform that is referenced by games.";
    private const string PlatformTypeRequiredMessage = "Platform type is required.";

    private readonly IUnitOfWork _uow = unitOfWork;

    public async Task ValidateCreatePlatformRequestAsync(CreatePlatformRequest request, CancellationToken ct = default)
    {
        ValidatePlatformTypeIsNotNullOrWhiteSpace(request.Type);

        var type = request.Type.Trim();

        if (await _uow.Platforms.ExistsByTypeAsync(type, ct))
        {
            throw new InvalidOperationException(PlatformTypeMustBeUniqueMessage);
        }
    }

    public async Task ValidateUpdatePlatformRequestAsync(UpdatePlatformRequest request, CancellationToken ct = default)
    {
        await ValidatePlatformExistsAsync(request.Id, ct);

        ValidatePlatformTypeIsNotNullOrWhiteSpace(request.Type);

        var type = request.Type.Trim();

        if (await _uow.Platforms.ExistsByTypeOtherAsync(request.Id, type, ct))
        {
            throw new InvalidOperationException(PlatformTypeMustBeUniqueMessage);
        }
    }

    public async Task EnsurePlatformHasNoGamesAsync(Guid id, CancellationToken ct = default)
    {
        if (await _uow.Platforms.HasGamesAsync(id, ct))
        {
            throw new InvalidOperationException(PlatformHasGamesMessage);
        }
    }

    public static void ValidatePlatformTypeIsNotNullOrWhiteSpace(string type)
    {
        if (string.IsNullOrWhiteSpace(type))
        {
            throw new ArgumentException(PlatformTypeRequiredMessage, nameof(type));
        }
    }
}
