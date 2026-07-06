namespace Domain.Interfaces;

public interface IHasTranslations<TTranslation>
{
    ICollection<TTranslation> Translations { get; }
}