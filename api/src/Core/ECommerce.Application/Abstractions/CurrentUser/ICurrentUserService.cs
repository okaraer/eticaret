namespace ECommerce.Application.Abstractions.CurrentUser;

public interface ICurrentUserService
{
    string? UserId { get; }
    string? UserEmail { get; }
    IReadOnlyList<string> Roles { get; }
}
