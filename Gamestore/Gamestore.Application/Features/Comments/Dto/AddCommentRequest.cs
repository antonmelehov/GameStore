namespace Gamestore.Application.Features.Comments.Dto;

public sealed class AddCommentRequest
{
    public CreateCommentDto Comment { get; set; } = null!;

    public Guid? ParentId { get; set; }

    public string? Action { get; set; }
}