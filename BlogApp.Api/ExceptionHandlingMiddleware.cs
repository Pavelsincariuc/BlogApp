using BlogApp.Services;

namespace BlogApp.Api;

// Маленький класс для ответа об ошибке. Клиент получит JSON: { "error": "текст" }
public class ErrorResponse
{
    public string Error { get; set; } = "";
}

public class ExceptionHandlingMiddleware
{
    // Тут храним кто идёт следующим в очереди охранников
    private readonly RequestDelegate _next;

    // Конструктор: ASP.NET сам передаёт сюда next при запуске сервера
    public ExceptionHandlingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    // Этот метод ASP.NET вызывает на КАЖДЫЙ запрос
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // Иви дальше: эндпоинт, сервис, база
            await _next(context);
        }
        catch (NotFoundException ex)
        {
            // NotFoundException,  404
            await WriteError(context, 404, ex.Message);
        }
        catch (ConflictException ex)
        {
            //  ConflictException,  409
            await WriteError(context, 409, ex.Message);
        }
        catch (BadRequestException ex)
        {
            //  BadRequestException,  400
            await WriteError(context, 400, ex.Message);
        }
    }

   
    private async Task WriteError(HttpContext context, int statusCode, string message)
    {
        ErrorResponse response = new ErrorResponse();
        response.Error = message;

        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(response);
    }
}