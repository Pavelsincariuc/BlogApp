using BlogApp.Services;
using BlogApp.Services.DTOs;
using BlogApp.Services.ServicesInterfaces;
namespace BlogApp.Api.Endpoints;

public static class BlogEndpoints
{
    public static void Map(WebApplication app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/blogs").WithTags("Blogs");

        // /api/blogs или /api/blogs?userId=...
        group.MapGet("/", (Guid? userId, IBlogService blogService) =>
        {
            List<BlogDto> blogs = blogService.GetAll(userId);
            return Results.Ok(blogs);
        });

        group.MapGet("/{id:guid}", (Guid id, IBlogService blogService) =>
        {
            BlogDto? blog = blogService.GetById(id);

            if (blog == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(blog);
        });

        group.MapPost("/", (CreateBlogRequest request, IBlogService blogService) =>
        {
            BlogDto created = blogService.Create(request);
            return Results.Created("/api/blogs/" + created.Id, created);
        });

        group.MapPut("/{id:guid}", (Guid id, UpdateBlogRequest request, IBlogService blogService) =>
        {
            BlogDto? updated = blogService.Update(id, request);

            if (updated == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(updated);
        });

        group.MapDelete("/{id:guid}", (Guid id, IBlogService blogService) =>
        {
            bool deleted = blogService.Delete(id);

            if (deleted == false)
            {
                return Results.NotFound();
            }

            return Results.NoContent();
        });
    }
}