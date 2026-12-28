namespace BlogApp.Services.DTOs;

public class UpdateBlogRequest
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}