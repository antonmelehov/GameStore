using Gamestore.Application.Features.Publishers.Dto;

namespace Gamestore.Application.Abstractions.Validation;

public interface IPublisherServiceValidator : IServicesValidator
{
    Task ValidateCreatePublisherRequestAsync(CreatePublisherRequest request, CancellationToken ct = default);

    Task ValidateUpdatePublisherRequestAsync(UpdatePublisherRequest request, CancellationToken ct = default);

    Task EnsurePublisherHasNoGamesAsync(Guid id, CancellationToken ct = default);
}