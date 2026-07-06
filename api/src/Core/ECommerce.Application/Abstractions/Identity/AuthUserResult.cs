namespace ECommerce.Application.Abstractions.Identity;

public sealed record AuthUserResult(
    Guid UserId,
    string Email,
    IReadOnlyList<string> Roles);
