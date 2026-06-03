namespace Application.Common.Interfaces;

public interface ITranslationService
{
    string Get(string key, string language = "de");
    string GetEmailTemplate(string template, string language, params (string key, string value)[] replacements);
}