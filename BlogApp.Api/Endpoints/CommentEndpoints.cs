using BlogApp.Services;
using BlogApp.Services.DTOs;
using BlogApp.Services.ServicesInterfaces;
namespace BlogApp.Api.Endpoints;

public static class CommentEndpoints
{
    public static void Map(WebApplication app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/comments").WithTags("Comments");

        // /api/comments или /api/comments?blogId=...
        group.MapGet("/", (Guid? blogId, ICommentService commentService) =>
        {
            List<CommentDto> comments = commentService.GetAll(blogId);
            return Results.Ok(comments);
        });

        group.MapGet("/{id:guid}", (Guid id, ICommentService commentService) =>
        {
            CommentDto? comment = commentService.GetById(id);

            if (comment == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(comment);
        });

        group.MapPost("/", (CreateCommentRequest request, ICommentService commentService) =>
        {
            CommentDto created = commentService.Create(request);
            return Results.Created("/api/comments/" + created.Id, created);
        });

        group.MapPut("/{id:guid}", (Guid id, UpdateCommentRequest request, ICommentService commentService) =>
        {
            CommentDto? updated = commentService.Update(id, request);

            if (updated == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(updated);
        });

        group.MapDelete("/{id:guid}", (Guid id, ICommentService commentService) =>
        {
            bool deleted = commentService.Delete(id);

            if (deleted == false)
            {
                return Results.NotFound();
            }

            return Results.NoContent();
        });
    }
}