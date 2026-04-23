using AutoMapper;
using Gamestore.Application.Abstractions.Persistence;
using Gamestore.Application.Abstractions.Services;
using Gamestore.Application.Abstractions.Validation;
using Gamestore.Application.Features.Platforms.Dto;
using Gamestore.Domain.Entities;

namespace Gamestore.Application.Features.Platforms;

public sealed class PlatformService(IUnitOfWork uow, IMapper mapper, IPlatformServiceValidator validator) : IPlatformService
{
    private readonly IUnitOfWork _uow = uow;
    private readonly IMapper _mapper = mapper;
    private readonly IPlatformServiceValidator _validator = validator;

    public async Task<IReadOnlyList<PlatformResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var list = await _uow.Platforms.GetAllAsync(ct);
        return [.. list.Select(_mapper.Map<PlatformResponse>)];
    }

    public async Task<PlatformResponse?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _uow.Platforms.GetByIdAsync(id, ct);
        return entity is null ? null : _mapper.Map<PlatformResponse>(entity);
    }

    public async Task<IReadOnlyList<PlatformResponse>> GetByGameKeyAsync(string key, CancellationToken ct = default)
    {
        var list = await _uow.Platforms.GetByGameKeyAsync(key, ct);
        return [.. list.Select(_mapper.Map<PlatformResponse>)];
    }

    public async Task<PlatformResponse> CreateAsync(CreatePlatformRequest request, CancellationToken ct = default)
    {
        await _validator.ValidateCreatePlatformRequestAsync(request, ct);

        var type = request.Type.Trim();

        var entity = new Platform
        {
            Id = Guid.NewGuid(),
            Type = type,
        };

        await _uow.Platforms.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);

        return _mapper.Map<PlatformResponse>(entity);
    }

    public async Task<PlatformResponse> UpdateAsync(UpdatePlatformRequest request, CancellationToken ct = default)
    {
        await _validator.ValidateUpdatePlatformRequestAsync(request, ct);

        var entity = await _uow.Platforms.GetByIdAsync(request.Id, ct) ?? throw new KeyNotFoundException($"Platform with provided id does not exist. Id: {request.Id}");

        entity.Type = request.Type.Trim();

        await _uow.Platforms.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);

        return _mapper.Map<PlatformResponse>(entity);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        await _validator.ValidatePlatformExistsAsync(id, ct);

        await _validator.EnsurePlatformHasNoGamesAsync(id, ct);

        await _uow.Platforms.DeleteAsync(id, ct);
        await _uow.SaveChangesAsync(ct);
    }
}
