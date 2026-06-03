using Domain.Enums;

namespace Application.Common.Exceptions;

public class BaseException : Exception
{
    public ErrorCode ErrorCode { get; set; }

    public BaseException(ErrorCode errorCode, string message) : base(message)
    {
        ErrorCode = errorCode;
    }
}
