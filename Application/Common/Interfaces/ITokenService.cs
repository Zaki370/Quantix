using System.Security.Claims;

namespace Application.Common.Interfaces;

public interface ITokenService
{
    string GenerateToken(IEnumerable<Claim> claims);
    string GenerateRefreshToken();
}