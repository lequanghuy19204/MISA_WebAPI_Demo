namespace MISA.Core.Exceptions;

public class NotFoundException : BaseException                  
{                                                               
    public NotFoundException(string message)        
        : base(                                                 
            statusCode: 404,                                    
            errorCode: "NOT_FOUND",                             
            message: message,
            devMessage: message)      
    {                                                           
    }

    public NotFoundException(string resource, object id)        
        : base(                                                 
            statusCode: 404,                                    
            errorCode: "NOT_FOUND",                             
            message: $"{resource} với id '{id}' không tồn tại", 
            devMessage: $"Resource: {resource}, Id: {id}")      
    {                                                           
    }                                                           
}