using System.Text.Json;
using MISA.Core.Exceptions;
using Microsoft.AspNetCore.Http;
namespace MISA.Core.Middleware;
/// <summary>
/// Middleware bắt tất cả exception và trả về response chuẩn
/// Đặt ở đầu pipeline để catch mọi exception từ các middleware/controller phía sau
/// </summary>
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    
    // Constructor nhận RequestDelegate để gọi middleware tiếp theo
    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // Gọi middleware/controller tiếp theo
            await _next(context);
        }
        catch (Exception ex)
        {
            // Xử lý exception và trả response
            await HandleExceptionAsync(context, ex);
        }
    }
    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        
        var response = new ErrorResponse();
        // Phân loại exception để set status code và message phù hợp
        switch (exception)
        {
            case BaseException baseEx:
                // Custom exception của chúng ta
                context.Response.StatusCode = baseEx.StatusCode;
                response.ErrorCode = baseEx.ErrorCode;
                response.Message = baseEx.Message;
                response.DevMessage = baseEx.DevMessage;
                break;
                
            default:
                // Exception không mong đợi → 500
                context.Response.StatusCode = 500;
                response.ErrorCode = "INTERNAL_ERROR";
                response.Message = "Đã xảy ra lỗi hệ thống";
                response.DevMessage = exception.Message; // Chỉ show trong Development
                break;
        }
        var jsonOptions = new JsonSerializerOptions 
        { 
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase 
        };
        
        var jsonResponse = JsonSerializer.Serialize(response, jsonOptions);
        await context.Response.WriteAsync(jsonResponse);
    }
}