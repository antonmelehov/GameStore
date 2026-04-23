namespace Gamestore.Domain.Entities;

public sealed class Comment
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Body { get; set; } = string.Empty;

    public Guid GameId { get; set; }

    public Game Game { get; set; } = null!;

    public Guid? ParentCommentId { get; set; }

    public Comment? ParentComment { get; set; }

    public ICollection<Comment> ChildComments { get; set; } = [];

    public bool IsQuote { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; }
}