using ECommerce.Application.Abstractions.Identity;
using ECommerce.Domain.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Infrastructure.Auth;

public sealed class IdentityService : IIdentityService
{
    private readonly UserManager<IdentityUser<Guid>> _userManager;

    public IdentityService(UserManager<IdentityUser<Guid>> userManager)
    {
        _userManager = userManager;
    }

    public async Task<AuthUserResult?> ValidateUserAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
        {
            return null;
        }

        var isValid = await _userManager.CheckPasswordAsync(user, password);
        if (!isValid)
        {
            return null;
        }

        var roles = await _userManager.GetRolesAsync(user);
        return new AuthUserResult(user.Id, user.Email ?? email, roles.ToList());
    }

    public async Task<AuthUserResult> CreateUserAsync(string email, string password, string firstName, string lastName, string role = "Customer", CancellationToken cancellationToken = default)
    {
        var existingUser = await _userManager.FindByEmailAsync(email);
        if (existingUser is not null)
        {
            throw UserFriendlyException.BadRequest("Bu e-posta adresi zaten kullanýlýyor.", "Email");
        }

        var user = new IdentityUser<Guid>
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            var errors = result.Errors
                .Select(e => (Property: GetPropertyName(e.Code), Message: TranslateIdentityError(e)))
                .GroupBy(x => x.Property)
                .ToDictionary(g => g.Key, g => g.Select(x => x.Message).ToArray());

            throw new UserFriendlyException(errors, "Kullanýcý oluþturulamadý.");
        }

        await _userManager.AddToRoleAsync(user, role);

        var roles = await _userManager.GetRolesAsync(user);
        return new AuthUserResult(user.Id, user.Email ?? email, roles.ToList());
    }

    private static string GetPropertyName(string errorCode)
    {
        if (errorCode.Contains("Password", StringComparison.OrdinalIgnoreCase))
        {
            return "Password";
        }

        if (errorCode.Contains("Email", StringComparison.OrdinalIgnoreCase) ||
            errorCode.Contains("UserName", StringComparison.OrdinalIgnoreCase))
        {
            return "Email";
        }

        return string.Empty;
    }

    private static string TranslateIdentityError(IdentityError error) => error.Code switch
    {
        "PasswordTooShort" => "Þifre en az 8 karakter olmalýdýr.",
        "PasswordRequiresNonAlphanumeric" => "Þifre en az bir özel karakter içermelidir.",
        "PasswordRequiresDigit" => "Þifre en az bir rakam içermelidir.",
        "PasswordRequiresLower" => "Þifre en az bir küçük harf içermelidir.",
        "PasswordRequiresUpper" => "Þifre en az bir büyük harf içermelidir.",
        "PasswordRequiresUniqueChars" => "Þifre yeterli sayýda farklý karakter içermelidir.",
        "DuplicateUserName" or "DuplicateEmail" => "Bu e-posta adresi zaten kullanýlýyor.",
        "InvalidEmail" => "Geçersiz e-posta adresi.",
        "InvalidUserName" => "Geçersiz kullanýcý adý.",
        _ => error.Description
    };
}
