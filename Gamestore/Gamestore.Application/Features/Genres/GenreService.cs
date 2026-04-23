using AutoMapper;
using Gamestore.Application.Abstractions.Persistence;
using Gamestore.Application.Abstractions.Services;
using Gamestore.Application.Abstractions.Validation;
using Gamestore.Application.Features.Genres.Dto;
using Gamestore.Domain.Entities;

namespace Gamestore.Application.Features.Genres;

public sealed class GenreService(IUnitOfWork uow, IMapper mapper, IGenreServiceValidator validator) : IGenreService
{
    private readonly IUnitOfWork _uow = uow;
    private readonly IMapper _mapper = mapper;
    private readonly IGenreServiceValidator _validator = validator;

    public async Task<IReadOnlyList<GenreResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var list = await _uow.Genres.GetAllAsync(ct);
        return [.. list.Select(_mapper.Map<GenreResponse>)];
    }

    public async Task<GenreResponse?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _uow.Genres.GetByIdAsync(id, ct);
        return entity is null ? null : _mapper.Map<GenreResponse>(entity);
    }

    public async Task<IReadOnlyList<GenreResponse>> GetChildrenAsync(Guid parentId, CancellationToken ct = default)
    {
        var list = await _uow.Genres.GetChildrenAsync(parentId, ct);
        return [.. list.Select(_mapper.Map<GenreResponse>)];
    }

    public async Task<IReadOnlyList<GenreResponse>> GetByGameKeyAsync(string key, CancellationToken ct = default)
    {
        var list = await _uow.Genres.GetByGameKeyAsync(key, ct);
        return [.. list.Select(_mapper.Map<GenreResponse>)];
    }

    public async Task<GenreResponse> CreateAsync(CreateGenreRequest request, CancellationToken ct = default)
    {
        await _validator.ValidateCreateGenreRequestParametersAsync(request, ct);

        var entity = new Genre
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            ParentGenreId = request.ParentGenreId,
        };

        await _uow.Genres.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);

        return _mapper.Map<GenreResponse>(entity);
    }

    public async Task<GenreResponse> UpdateAsync(UpdateGenreRequest request, CancellationToken ct = default)
    {
        await _validator.ValidateUpdateGenreRequestParametersAsync(request, ct);

        var entity = await _uow.Genres.GetByIdAsync(request.Id, ct) ?? throw new KeyNotFoundException($"Genre with provided id does not exist. Id: {request.Id}");

        entity.Name = request.Name.Trim();
        entity.ParentGenreId = request.ParentGenreId;

        await _uow.Genres.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);

        return _mapper.Map<GenreResponse>(entity);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        await _validator.EnsureGenreCanBeDeletedAsync(id, ct);

        await _uow.Genres.DeleteAsync(id, ct);
        await _uow.SaveChangesAsync(ct);
    }
}
