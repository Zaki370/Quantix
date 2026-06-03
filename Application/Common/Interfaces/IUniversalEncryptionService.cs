namespace Application.Common.Interfaces;

public interface IUniversalEncryptionService
{
    string EncryptString(string plainText);
    string DecryptString(string encrypted);

    string EncryptObject<T>(T obj);
    T DecryptObject<T>(string encrypted);
}
