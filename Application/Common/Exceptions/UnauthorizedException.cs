using Domain.Enums;

namespace Application.Common.Exceptions;

public class UnauthorizedException : BaseException
{
    public UnauthorizedException(ErrorCode errorCode, string message = "Not Authorized")
        : base(errorCode, message)
    {
    }
}