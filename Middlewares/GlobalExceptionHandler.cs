using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Day3_WebApi.Middlewares;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        // 1. Ghi log lỗi chi tiết (Dành cho Developer)
        _logger.LogError(exception, "Đã xảy ra lỗi hệ thống: {Message}", exception.Message);

        // 2. Tạo đối tượng ProblemDetails chuẩn quốc tế (Dành cho Client)
        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Lỗi hệ thống (Internal Server Error)",
            Detail = "Một lỗi không mong muốn đã xảy ra. Vui lòng thử lại sau.",
            Instance = httpContext.Request.Path
        };

        // 3. Trả về JSON với Status 500
        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        // Trả về true để báo hiệu Exception đã được xử lý xong, không truyền đi tiếp nữa.
        return true;
    }
}
