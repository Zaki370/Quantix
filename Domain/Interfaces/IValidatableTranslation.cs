using Domain.Enums;

namespace Domain.Interfaces;

public interface IValidatableTranslation
{
    List<ErrorCode> Validate();
}