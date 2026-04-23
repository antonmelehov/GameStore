namespace Gamestore.Application.Features.Publishers.Dto;

public sealed class CreatePublisherDto
{
    public string CompanyName { get; init; } = null!;

    public string? HomePage { get; init; }

    public string? Description { get; init; }
}