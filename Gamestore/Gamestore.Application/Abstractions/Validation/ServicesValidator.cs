using Gamestore.Application.Abstractions.Persistence;

namespace Gamestore.Application.Abstractions.Validation;

public abstract class ServicesValidator(IUnitOfWork unitOfWork) : IServicesValidator
{
    private const string GenreNotExistErrorMessage = "Genre with provided id does not exist.";
    private const string PlatformNotExistErrorMessage = "Platform with provided id does not exist.";
    private const string PublisherNotExistErrorMessage = "Publisher with provided id does not exist.";
    private const string GameKeyNotExistErrorMessage = "Game with the specified key does not exist.";
    private const string GameKeyAlreadyExistsErrorMessage = "Game key already exists.";
    private const string AssociatedGamesErrorMessage = "Cannot delete an item associated with games.";

    private readonly IUnitOfWork _uow = unitOfWork;

    public async Task ValidateGenreExistsAsync(Guid id, CancellationToken ct = default)
    {
        _ = await _uow.Genres.GetByIdAsync(id, ct) ?? throw new KeyNotFoundException($"{GenreNotExistErrorMessage} Id: {id}");
    }

    public async Task ValidatePlatformExistsAsync(Guid id, CancellationToken ct = default)
    {
        _ = await _uow.Platforms.GetByIdAsync(id, ct) ?? throw new KeyNotFoundException($"{PlatformNotExistErrorMessage} Id: {id}");
    }

    public async Task ValidatePublisherExistsAsync(Guid id, CancellationToken ct = default)
    {
        _ = await _uow.Publishers.GetByIdAsync(id, ct) ?? throw new KeyNotFoundException($"{PublisherNotExistErrorMessage} Id: {id}");
    }

    public async Task ValidateGameKeyExistsAsync(string key, CancellationToken ct = default)
    {
        _ = await _uow.Games.GetByKeyAsync(key, ct) ?? throw new KeyNotFoundException($"{GameKeyNotExistErrorMessage} Key: {key}");
    }

    public async Task ValidateGameKeyIsUniqueAsync(string key, Guid? id = null, CancellationToken ct = default)
    {
        var notUnique = id is null ? await _uow.Games.ExistsByKeyAsync(key, ct) : await _uow.Games.ExistsByKeyOtherAsync(id.Value, key, ct);

        if (notUnique)
        {
            throw new InvalidOperationException($"{GameKeyAlreadyExistsErrorMessage} Key: {key}");
        }
    }

    public virtual async Task EnsureNoGamesAssociationsExistAsync(Guid id, CancellationToken ct = default)
    {
        var games = await _uow.Games.GetAllAsync(ct);
        var hasAssociatedGames = games.Any(g =>
            g.GameGenres.Any(gg => gg.GenreId == id) ||
            g.GamePlatforms.Any(gp => gp.PlatformId == id) ||
            g.PublisherId == id);

        if (hasAssociatedGames)
        {
            throw new InvalidOperationException(AssociatedGamesErrorMessage);
        }
    }
}
