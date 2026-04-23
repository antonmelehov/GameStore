namespace Gamestore.Application.Abstractions.Validation;

public interface IServicesValidator
{
    Task ValidateGenreExistsAsync(Guid id, CancellationToken ct = default);

    Task ValidatePlatformExistsAsync(Guid id, CancellationToken ct = default);

    Task ValidatePublisherExistsAsync(Guid id, CancellationToken ct = default);

    Task ValidateGameKeyExistsAsync(string key, CancellationToken ct = default);

    Task ValidateGameKeyIsUniqueAsync(string key, Guid? id = null, CancellationToken ct = default);

    Task EnsureNoGamesAssociationsExistAsync(Guid id, CancellationToken ct = default);
}