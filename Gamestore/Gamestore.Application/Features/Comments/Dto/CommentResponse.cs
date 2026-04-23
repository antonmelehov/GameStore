namespace Gamestore.Application.Features.Comments.Dto;

public sealed class CommentResponse
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Body { get; set; } = string.Empty;

    public List<CommentResponse> ChildComments { get; set; } = [];
}