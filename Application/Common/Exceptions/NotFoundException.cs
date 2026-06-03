using Domain.Enums;

namespace Application.Common.Exceptions;

public class NotFoundException : BaseException
{
    public NotFoundException(ErrorCode errorCode, string message = "Entity wurde nicht gefunden")
        : base(errorCode, message)
    {
    }
}