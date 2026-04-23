using Gamestore.Application.Features.Genres.Dto;

namespace Gamestore.Application.Abstractions.Validation;

public interface IGenreServiceValidator : IServicesValidator
{
    Task ValidateCreateGenreRequestParametersAsync(CreateGenreRequest request, CancellationToken ct = default);

    Task ValidateUpdateGenreRequestParametersAsync(UpdateGenreRequest request, CancellationToken ct = default);

    Task EnsureGenreCanBeDeletedAsync(Guid id, CancellationToken ct = default);
}