namespace ECommerce.Application.Abstractions.Security;

public interface ITokenService
{
    string GenerateAccessToken(string userId, string email, IEnumerable<string> roles);
}
