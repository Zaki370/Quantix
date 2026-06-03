using System.Security.Cryptography;
using Application.Common.Settings;
using Microsoft.Extensions.Options;

namespace Infrastructure.Security;

public sealed class RsaPublicKeyProvider : IDisposable
{
    private readonly RSA _rsa;

    public RsaPublicKeyProvider(IOptions<LicenseSettings> settings)
    {
        //var rawPath = settings.Value.PublicKeyPath ?? "License/public.pem";
        //string path = Path.IsPathRooted(rawPath)
        //    ? rawPath
        //    : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, rawPath);

        // bin/Debug/net8.0 → Projektordner
        var projectDir = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory)!.Parent!.Parent!.FullName;

        // Projektordner → Solution-Ebene
        var apiDir = Directory.GetParent(projectDir)!.FullName;
        var solutionDir = Directory.GetParent(apiDir)!.FullName;
        string path = Path.Combine(solutionDir, "License/public.pem");

        string pem = File.ReadAllText(path);

        _rsa = RSA.Create();
        _rsa.ImportFromPem(pem);
    }

    public RSA GetPublicKey() => _rsa;

    public void Dispose() => _rsa.Dispose();
}