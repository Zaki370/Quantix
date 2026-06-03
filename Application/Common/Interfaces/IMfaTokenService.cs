namespace Application.Common.Interfaces;

public interface IMfaTokenService
{
    string GenerateToken(Guid userId);
    bool TryValidateToken(string token, out Guid userId);
}
