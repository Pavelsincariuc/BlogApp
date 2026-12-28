using BlogApp.Services;
using BlogApp.Services.DTOs;
using BlogApp.Services.ServicesInterfaces;
namespace BlogApp.Api.Endpoints;

public static class UserEndpoints
{
    public static void Map(WebApplication app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/users").WithTags("Users");

        group.MapGet("/", (IUserService userService) =>
        {
            List<UserDto> users = userService.GetAll();
            return Results.Ok(users);
        });

        group.MapGet("/{id:guid}", (Guid id, IUserService userService) =>
        {
            UserDto? user = userService.GetById(id);

            if (user == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(user);
        });

        group.MapPost("/", (CreateUserRequest request, IUserService userService) =>
        {
            UserDto created = userService.Create(request);
            return Results.Created("/api/users/" + created.Id, created);
        });

        group.MapPut("/{id:guid}", (Guid id, UpdateUserRequest request, IUserService userService) =>
        {
            UserDto? updated = userService.Update(id, request);

            if (updated == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(updated);
        });

        group.MapDelete("/{id:guid}", (Guid id, IUserService userService) =>
        {
            bool deleted = userService.Delete(id);

            if (deleted == false)
            {
                return Results.NotFound();
            }

            return Results.NoContent();
        });
    }
}