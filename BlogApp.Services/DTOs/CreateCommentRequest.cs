namespace BlogApp.Services.DTOs;

public class CreateCommentRequest
{
    public string Text { get; set; } = string.Empty;
    public Guid BlogId { get; set; }
    public Guid UserId { get; set; }
}