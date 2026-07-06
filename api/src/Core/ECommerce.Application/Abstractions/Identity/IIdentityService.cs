namespace ECommerce.Application.Abstractions.Identity;

public interface IIdentityService
{
    Task<AuthUserResult?> ValidateUserAsync(string email, string password, CancellationToken cancellationToken = default);
    Task<AuthUserResult> CreateUserAsync(string email, string password, string firstName, string lastName, string role = "Customer", CancellationToken cancellationToken = default);
}
