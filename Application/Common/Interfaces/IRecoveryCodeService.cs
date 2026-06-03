namespace Application.Common.Interfaces;

public interface IRecoveryCodeService
{
    List<string> Generate(int count = 10);

    string Hash(string code);

    bool Verify(string code, string hash);
}