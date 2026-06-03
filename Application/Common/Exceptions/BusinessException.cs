using Domain.Enums;

namespace Application.Common.Exceptions;

public class BusinessException : BaseException
{
    public BusinessException(ErrorCode errorCode, string message)
        : base(errorCode, message)
    {
    }
}