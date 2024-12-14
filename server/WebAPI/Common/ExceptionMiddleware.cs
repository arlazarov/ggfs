using System.ComponentModel.DataAnnotations;

namespace WebAPI.Common;

public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) {}
}

public class CustomException : Exception
{
    public int StatusCode { get; }

    public CustomException(string message, int statusCode = 400) : base(message)
    {
        StatusCode = statusCode;
    }
}

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next,
                               ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            var errorId = Guid.NewGuid().ToString();
            var baseException = ex.GetBaseException();

            int statusCode = GetStatusCode(ex);

            _logger.LogError(
                ex, "ErrorId: {ErrorId}. Exception: {Type}. Message: {Message}",
                errorId, ex.GetType().Name, ex.Message);

            if (_logger.IsEnabled(LogLevel.Debug))
            {
                _logger.LogDebug(
                    baseException,
                    "Base exception details for ErrorId: {ErrorId}", errorId);
            }

            var errorDetails = new ErrorDetails(
                errorId, GetErrorMessage(baseException, statusCode),
                statusCode);

            var isHtmlRequested =
                context.Request.Headers["Accept"].ToString().Split(',').Any(
                    h => h.Trim().Equals("text/html",
                                         StringComparison.OrdinalIgnoreCase));

            context.Response.ContentType =
                isHtmlRequested ? "text/html" : "application/json";
            context.Response.StatusCode = statusCode;

            await WriteErrorResponse(context, errorDetails);
        }
    }

    private static int GetStatusCode(Exception ex) => ex switch {
        ValidationException => StatusCodes.Status400BadRequest,
        NotFoundException => StatusCodes.Status404NotFound,
        UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
        CustomException custom => custom.StatusCode,
        _ => StatusCodes.Status500InternalServerError
    };

    private static string GetErrorMessage(Exception exception,
                                          int statusCode) =>
        statusCode == StatusCodes.Status500InternalServerError
            ? "An internal error occurred. Please use the error ID for support."
            : exception.Message;

    private static async Task WriteErrorResponse(HttpContext context,
                                                 ErrorDetails errorDetails)
    {
        if (context.Response.ContentType == "application/json")
        {
            await context.Response.WriteAsync(errorDetails.ToString());
        }
        else
        {
            await context.Response.WriteAsync(
                $"<html><body><h1>{errorDetails.Message}</h1></body></html>");
        }
    }
}

public class ErrorDetails
{
    public string ErrorId { get; set; } = Guid.NewGuid().ToString();
    public string Message { get; set; } = "An error occurred.";
    public int StatusCode { get; set; } =
        StatusCodes.Status500InternalServerError;

    public ErrorDetails() {}

    public ErrorDetails(string errorId, string message, int statusCode)
    {
        ErrorId = errorId;
        Message = message;
        StatusCode = statusCode;
    }

    public override string ToString() =>
        System.Text.Json.JsonSerializer.Serialize(this);
}
