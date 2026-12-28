namespace BlogApp.Services.DTOs;

public class CreateBlogRequest
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public Guid UserId { get; set; }
}