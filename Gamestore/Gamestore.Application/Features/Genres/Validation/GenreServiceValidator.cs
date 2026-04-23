using Gamestore.Application.Abstractions.Persistence;
using Gamestore.Application.Abstractions.Validation;
using Gamestore.Application.Features.Genres.Dto;

namespace Gamestore.Application.Features.Genres.Validation;

public sealed class GenreServiceValidator(IUnitOfWork unitOfWork) : ServicesValidator(unitOfWork), IGenreServiceValidator
{
    private const string GenreNotExistErrorMessage = "Genre with provided id does not exist.";
    private const string GenreNameUniqueErrorMessage = "Genre name must be unique.";
    private const string GenreParentSelfErrorMessage = "A genre cannot be its own parent.";
    private const string ParentGenreNotExistErrorMessage = "Parent genre does not exist.";
    private const string DeleteGenreWithSubGenresErrorMessage = "Cannot delete a genre that has sub-genres.";
    private const string DeleteGenreWithAssociatedGamesErrorMessage = "Cannot delete a genre that is associated with games.";

    private readonly IUnitOfWork _uow = unitOfWork;

    public async Task ValidateCreateGenreRequestParametersAsync(CreateGenreRequest request, CancellationToken ct = default)
    {
        var name = request.Name.Trim();

        if (await _uow.Genres.ExistsByNameAsync(name, ct))
        {
            throw new InvalidOperationException(GenreNameUniqueErrorMessage);
        }

        if (request.ParentGenreId is Guid parentId)
        {
            _ = await _uow.Genres.GetByIdAsync(parentId, ct) ?? throw new KeyNotFoundException($"{ParentGenreNotExistErrorMessage} Id: {parentId}");
        }
    }

    public async Task ValidateUpdateGenreRequestParametersAsync(UpdateGenreRequest request, CancellationToken ct = default)
    {
        var existing = await _uow.Genres.GetByIdAsync(request.Id, ct) ?? throw new KeyNotFoundException($"{GenreNotExistErrorMessage} Id: {request.Id}");

        var name = request.Name.Trim();

        if (await _uow.Genres.ExistsByNameOtherAsync(existing.Id, name, ct))
        {
            throw new InvalidOperationException(GenreNameUniqueErrorMessage);
        }

        if (request.ParentGenreId is Guid parentId)
        {
            if (parentId == existing.Id)
            {
                throw new InvalidOperationException(GenreParentSelfErrorMessage);
            }

            _ = await _uow.Genres.GetByIdAsync(parentId, ct) ?? throw new KeyNotFoundException($"{ParentGenreNotExistErrorMessage} Id: {parentId}");
        }
    }

    public async Task EnsureGenreCanBeDeletedAsync(Guid id, CancellationToken ct = default)
    {
        await ValidateGenreExistsAsync(id, ct);

        var hasSubGenres = await _uow.Genres.HasChildrenAsync(id, ct);
        if (hasSubGenres)
        {
            throw new InvalidOperationException(DeleteGenreWithSubGenresErrorMessage);
        }

        var hasGames = await _uow.Genres.HasGamesAsync(id, ct);
        if (hasGames)
        {
            throw new InvalidOperationException(DeleteGenreWithAssociatedGamesErrorMessage);
        }
    }
}