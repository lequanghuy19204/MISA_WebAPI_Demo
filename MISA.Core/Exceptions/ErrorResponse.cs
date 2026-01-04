namespace MISA.Core.Exceptions;

/// <summary>                                               
/// Format chuẩn khi trả về lỗi cho client                  
/// </summary>                                              
public class ErrorResponse                                  
{                                                           
    public string ErrorCode { get; set; } = string.Empty;   
    public string Message { get; set; } = string.Empty;     
    public string? DevMessage { get; set; }                 
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;                                                     
} 