using Domain.Enums;

namespace Domain.Interfaces;

public interface ITranslatable
{
    Language Language { get; set; }
}