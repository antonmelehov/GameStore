using Gamestore.Application.Abstractions.Persistence;
using Gamestore.Application.Abstractions.Validation;
using Gamestore.Application.Features.Games.Dto;

namespace Gamestore.Application.Features.Games.Validation;

public sealed class GameServiceValidator(IUnitOfWork unitOfWork) : ServicesValidator(unitOfWork), IGameServiceValidator
{
    private const string GameNotExistErrorMessage = "Game with provided id does not exist.";

    private const string InvalidReferencesErrorMessage = "Genres, platforms or publisher do not exist.";

    private readonly IUnitOfWork _uow = unitOfWork;

    public async Task ValidateGameExistsAsync(Guid id, CancellationToken ct = default)
    {
        _ = await _uow.Games.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"{GameNotExistErrorMessage} Id: {id}");
    }

    public async Task ValidateCreateGameRequestParametersAsync(CreateGameRequest request, CancellationToken ct = default)
    {
        var genreIds = request.Genres.Distinct().ToList();
        var platformIds = request.Platforms.Distinct().ToList();

        var genresExist = await _uow.Genres.AllExistAsync(genreIds, ct);
        var platformsExist = await _uow.Platforms.AllExistAsync(platformIds, ct);
        var publisherExists = await _uow.Publishers.ExistsByIdAsync(request.Publisher, ct);

        if (!genresExist || !platformsExist || !publisherExists)
        {
            throw new ArgumentException(InvalidReferencesErrorMessage, nameof(request));
        }
    }

    public async Task ValidateUpdateGameRequestParametersAsync(UpdateGameRequest request, CancellationToken ct = default)
    {
        var genreIds = request.Genres.Distinct().ToList();
        var platformIds = request.Platforms.Distinct().ToList();

        var genresExist = await _uow.Genres.AllExistAsync(genreIds, ct);
        var platformsExist = await _uow.Platforms.AllExistAsync(platformIds, ct);
        var publisherExists = await _uow.Publishers.ExistsByIdAsync(request.Publisher, ct);

        if (!genresExist || !platformsExist || !publisherExists)
        {
            throw new ArgumentException(InvalidReferencesErrorMessage, nameof(request));
        }
    }
}
