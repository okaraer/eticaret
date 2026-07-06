namespace ECommerce.Application.DTOs.Auth;

public sealed record AuthResponseDto(
    Guid UserId,
    string Email,
    string AccessToken,
    IReadOnlyList<string> Roles);
