using Gamestore.Application.Features.Games.Dto;

namespace Gamestore.Application.Abstractions.Validation;

public interface IGameServiceValidator : IServicesValidator
{
    Task ValidateGameExistsAsync(Guid id, CancellationToken ct = default);

    Task ValidateCreateGameRequestParametersAsync(CreateGameRequest request, CancellationToken ct = default);

    Task ValidateUpdateGameRequestParametersAsync(UpdateGameRequest request, CancellationToken ct = default);
}