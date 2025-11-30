using Services.Exceptions;
using Shared.DTOs.Errors;

namespace SchoolSystem.Web.Middlewares;

public class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

    public GlobalExceptionHandlerMiddleware(RequestDelegate next ,ILogger<GlobalExceptionHandlerMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
            if(context.Response.StatusCode == StatusCodes.Status404NotFound)
                await HandleNotFoundApiAsync(context);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Something went Wrong ==> : {ex.Message}");
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleNotFoundApiAsync(HttpContext context)
    {
        // 1. change Content Type
        context.Response.ContentType = "application/json";
        // 2. Write Response in body
        var response = new ErrorDetailsDto()
        {
            StatusCode = StatusCodes.Status404NotFound,
            ErrorMessage = $"API Not Found : {context.Request.Path}"
        }.ToString();
        await context.Response.WriteAsync(response);
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        // 2. change Content Type
        context.Response.ContentType = "application/json";

        var response = new ErrorDetailsDto()
        {
            ErrorMessage = ex.Message
        };

        // 1. Change Status Code
        //context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.StatusCode = ex switch
        {
            // Not Found Exception
            NotFoundException => StatusCodes.Status404NotFound,
            // Unauthorized Exception
            UnathrizationException => StatusCodes.Status401Unauthorized,
            //validation Exception
            ValidationExceptions  VEx=> HandleValidationException(VEx,response),
            // Default
            (_) => StatusCodes.Status500InternalServerError
        };
        //var responseJson = JsonSerializer.Serialize(response);
        response.StatusCode = context.Response.StatusCode;
        await context.Response.WriteAsync(response.ToString());
    }

    private int HandleValidationException(ValidationExceptions vEx, ErrorDetailsDto response)
    {
        response.Errors = vEx.Errors;
        return StatusCodes.Status400BadRequest;
    }
}
