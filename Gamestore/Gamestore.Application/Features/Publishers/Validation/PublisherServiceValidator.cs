using Gamestore.Application.Abstractions.Persistence;
using Gamestore.Application.Abstractions.Validation;
using Gamestore.Application.Features.Publishers.Dto;

namespace Gamestore.Application.Features.Publishers.Validation;

public sealed class PublisherServiceValidator(IUnitOfWork unitOfWork) : ServicesValidator(unitOfWork), IPublisherServiceValidator
{
    private const string PublisherNameMustBeUniqueMessage = "Publisher company name must be unique.";
    private const string PublisherHasGamesMessage = "Cannot delete publisher that has related games.";
    private const string PublisherNameRequiredMessage = "Publisher company name is required.";
    private const string PublisherMustNotBeNullMessage = "Publisher payload is required.";
    private readonly IUnitOfWork _uow = unitOfWork;

    public async Task ValidateCreatePublisherRequestAsync(CreatePublisherRequest request, CancellationToken ct = default)
    {
        ValidatePublisherPayloadNotNull(request.Publisher, nameof(request));

        ValidatePublisherNameNotEmpty(request.Publisher.CompanyName, nameof(request));

        var name = request.Publisher.CompanyName.Trim();

        if (await _uow.Publishers.ExistsByCompanyNameAsync(name, ct))
        {
            throw new InvalidOperationException(PublisherNameMustBeUniqueMessage);
        }
    }

    public async Task ValidateUpdatePublisherRequestAsync(UpdatePublisherRequest request, CancellationToken ct = default)
    {
        var dto = request.Publisher;
        ValidatePublisherPayloadNotNull(dto, nameof(request));

        await ValidatePublisherExistsAsync(dto.Id, ct);

        ValidatePublisherNameNotEmpty(dto.CompanyName, nameof(request));

        var newName = dto.CompanyName.Trim();

        if (await _uow.Publishers.ExistsByCompanyNameOtherAsync(dto.Id, newName, ct))
        {
            throw new InvalidOperationException(PublisherNameMustBeUniqueMessage);
        }
    }

    public async Task EnsurePublisherHasNoGamesAsync(Guid id, CancellationToken ct = default)
    {
        if (await _uow.Publishers.HasGamesAsync(id, ct))
        {
            throw new InvalidOperationException(PublisherHasGamesMessage);
        }
    }

    public static void ValidatePublisherPayloadNotNull(object? publisherPayload, string paramName)
    {
        if (publisherPayload is null)
        {
            throw new ArgumentException(PublisherMustNotBeNullMessage, paramName);
        }
    }

    private static void ValidatePublisherNameNotEmpty(string? companyName, string paramName)
    {
        if (string.IsNullOrWhiteSpace(companyName))
        {
            throw new ArgumentException(PublisherNameRequiredMessage, paramName);
        }
    }
}