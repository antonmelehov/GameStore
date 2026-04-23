using AutoMapper;
using Gamestore.Application.Features.Games.Dto;
using Gamestore.Application.Features.Genres.Dto;
using Gamestore.Application.Features.Platforms.Dto;
using Gamestore.Application.Features.Publishers.Dto;
using Gamestore.Domain.Entities;

namespace Gamestore.Application.Common.Mapping;

public sealed class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Game, GameResponse>();
        CreateMap<Genre, GenreResponse>();
        CreateMap<Platform, PlatformResponse>();
        CreateMap<Publisher, PublisherResponse>();
    }
}