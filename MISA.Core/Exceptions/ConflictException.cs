namespace MISA.Core.Exceptions;

public class ConflictException : BaseException              
{
    public ConflictException(string message)    
        : base(                                            
            statusCode: 409,                                
            errorCode: "CONFLICT",                          
            message: message,       
            devMessage: message)      
    {                                                       
    }

    public ConflictException(string field, string value)    
        : base(                                            
            statusCode: 409,                                
            errorCode: "CONFLICT",                          
            message: $"{field} '{value}' đã tồn tại",       
            devMessage: $"Duplicate {field}: {value}")      
    {                                                       
    }                                                       
} 