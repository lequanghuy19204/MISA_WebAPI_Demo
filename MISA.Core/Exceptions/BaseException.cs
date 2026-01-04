namespace MISA.Core.Exceptions;

/// <summary>
/// Base exception class cho toàn bộ ứng dụng
/// Chứa ErrorCode và DevMessage để debug
/// </summary>
public abstract class BaseException : Exception
{
    public int StatusCode { get; }
    public string ErrorCode { get; }
    public string? DevMessage { get; } 
    
    protected BaseException(
        int statusCode, 
        string errorCode, 
        string message, 
        string? devMessage = null) 
        : base(message)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode;
        DevMessage = devMessage;
    }
}