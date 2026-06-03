using Domain.Enums;

namespace Application.Common.Exceptions;

public class ConflictException : BaseException
{
    public ConflictException(ErrorCode errorCode, string message)
        : base(errorCode, message)
    {
        
    }
}

