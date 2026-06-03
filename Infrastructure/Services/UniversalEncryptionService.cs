using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Enums;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Infrastructure.Services;

public class UniversalEncryptionService : IUniversalEncryptionService
{
    private readonly byte[] _key;

    public UniversalEncryptionService(IConfiguration config)
    {
        var keyBase64 = config["EncryptionKey"];
        if (string.IsNullOrWhiteSpace(keyBase64))
            throw new Exception("EncryptionKey is missing in configuration.");

        _key = Convert.FromBase64String(keyBase64);

        if (_key.Length != 32)
            throw new Exception("EncryptionKey must be 32 bytes (Base64-encoded).");
    }

    public string EncryptString(string plainText)
    {
        try
        {
            var nonce = RandomNumberGenerator.GetBytes(12);
            var plaintextBytes = Encoding.UTF8.GetBytes(plainText);
            var ciphertext = new byte[plaintextBytes.Length];
            var tag = new byte[16];

#pragma warning disable SYSLIB0050
            using var aes = new AesGcm(_key);
#pragma warning restore SYSLIB0050

            aes.Encrypt(nonce, plaintextBytes, ciphertext, tag);

            return Convert.ToBase64String(
                nonce.Concat(ciphertext).Concat(tag).ToArray()
            );
        }
        catch (Exception ex)
        {

            throw new ValidationException(ErrorCode.VALIDATION_ERROR, $"Fehler beim Verschlüsseln der Zeichenkette: {ex.Message}");
        }
    }

    public string DecryptString(string encrypted)
    {
        try { 
        var data = Convert.FromBase64String(encrypted);

        var nonce = data[..12];
        var tag = data[^16..];
        var ciphertext = data[12..^16];

#pragma warning disable SYSLIB0050
        using var aes = new AesGcm(_key);
#pragma warning restore SYSLIB0050

        var plaintext = new byte[ciphertext.Length];
        aes.Decrypt(nonce, ciphertext, tag, plaintext);

        return Encoding.UTF8.GetString(plaintext);
        }
        catch (Exception ex)
        {

            throw new ValidationException(ErrorCode.VALIDATION_ERROR, $"Fehler beim Verschlüsseln der Zeichenkette: {ex.Message}");
        }
    }

    public string EncryptObject<T>(T obj)
    {
        try
        {
            Console.Write($"AAAAAAAAAAAAAA");
            var json = JsonSerializer.Serialize(obj);
            Console.Write($"BBBBBBBBBBBBB");
        return EncryptString(json);
        }
        catch (Exception ex)
        {
            Console.Write($"CCCCCCCCCCC");
            throw new ValidationException(ErrorCode.VALIDATION_ERROR, $"Fehler beim Verschlüsseln der Zeichenkette: {ex.Message}");
        }
    }

    public T DecryptObject<T>(string encrypted)
    {
        try
        { 
        var json = DecryptString(encrypted);
        return JsonSerializer.Deserialize<T>(json)!;
        }
        catch (Exception ex)
        {

            throw new ValidationException(ErrorCode.VALIDATION_ERROR, $"Fehler beim Verschlüsseln der Zeichenkette: {ex.Message}");
        }
    }
}
