using AutoMapper;
using Gamestore.Application.Abstractions.Persistence;
using Gamestore.Application.Abstractions.Services;
using Gamestore.Application.Abstractions.Validation;
using Gamestore.Application.Features.Games.Dto;
using Gamestore.Application.Features.Publishers.Dto;
using Gamestore.Domain.Entities;

namespace Gamestore.Application.Features.Publishers;

public sealed class PublisherService(IUnitOfWork uow, IMapper mapper, IPublisherServiceValidator validator) : IPublisherService
{
    private readonly IUnitOfWork _uow = uow;
    private readonly IMapper _mapper = mapper;
    private readonly IPublisherServiceValidator _validator = validator;

    public async Task<PublisherResponse> CreateAsync(CreatePublisherRequest request, CancellationToken ct = default)
    {
        await _validator.ValidateCreatePublisherRequestAsync(request, ct);

        var dto = request.Publisher!;
        var name = dto.CompanyName.Trim();

        var entity = new Publisher
        {
            Id = Guid.NewGuid(),
            CompanyName = name,
            HomePage = string.IsNullOrWhiteSpace(dto.HomePage) ? null : dto.HomePage.Trim(),
            Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
        };

        await _uow.Publishers.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);

        return _mapper.Map<PublisherResponse>(entity);
    }

    public async Task<PublisherResponse> UpdateAsync(UpdatePublisherRequest request, CancellationToken ct = default)
    {
        await _validator.ValidateUpdatePublisherRequestAsync(request, ct);

        var dto = request.Publisher!;
        var entity = await _uow.Publishers.GetByIdAsync(dto.Id, ct) ?? throw new KeyNotFoundException($"Publisher with provided id does not exist. Id: {dto.Id}");

        entity.CompanyName = dto.CompanyName.Trim();
        entity.HomePage = string.IsNullOrWhiteSpace(dto.HomePage) ? null : dto.HomePage.Trim();
        entity.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();

        await _uow.Publishers.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);

        return _mapper.Map<PublisherResponse>(entity);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        await _validator.ValidatePublisherExistsAsync(id, ct);

        await _validator.EnsurePublisherHasNoGamesAsync(id, ct);

        await _uow.Publishers.DeleteAsync(id, ct);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task<PublisherResponse?> GetByCompanyNameAsync(string companyName, CancellationToken ct = default)
    {
        var entity = await _uow.Publishers.GetByCompanyNameAsync(companyName, ct);
        return entity is null ? null : _mapper.Map<PublisherResponse>(entity);
    }

    public async Task<IReadOnlyList<PublisherResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var list = await _uow.Publishers.GetAllAsync(ct);
        return [.. list.Select(_mapper.Map<PublisherResponse>)];
    }

    public async Task<PublisherResponse?> GetByGameKeyAsync(string gameKey, CancellationToken ct = default)
    {
        var entity = await _uow.Publishers.GetByGameKeyAsync(gameKey, ct);
        return entity is null ? null : _mapper.Map<PublisherResponse>(entity);
    }

    public async Task<(bool NotFound, IReadOnlyList<GameResponse> Games)> GetGamesByPublisherNameAsync(string companyName, CancellationToken ct = default)
    {
        var publisher = await _uow.Publishers.GetByCompanyNameAsync(companyName, ct);
        if (publisher is null)
        {
            return (true, Array.Empty<GameResponse>());
        }

        var games = await _uow.Games.GetByPublisherIdAsync(publisher.Id, ct);
        var mapped = games.Select(_mapper.Map<GameResponse>).ToArray();

        return (false, mapped);
    }
}
