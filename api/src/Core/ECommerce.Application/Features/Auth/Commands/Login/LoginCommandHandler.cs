using ECommerce.Application.Abstractions.Identity;
using ECommerce.Application.Abstractions.Security;
using ECommerce.Application.DTOs.Auth;
using ECommerce.Domain.Exceptions;
using MediatR;

namespace ECommerce.Application.Features.Auth.Commands.Login;

public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponseDto>
{
    private readonly IIdentityService _identityService;
    private readonly ITokenService _tokenService;

    public LoginCommandHandler(IIdentityService identityService, ITokenService tokenService)
    {
        _identityService = identityService;
        _tokenService = tokenService;
    }

    public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _identityService.ValidateUserAsync(request.Email, request.Password, cancellationToken);
        if (user is null)
        {
            throw UserFriendlyException.BadRequest("Geçersiz e-posta veya þifre.");
        }

        var token = _tokenService.GenerateAccessToken(user.UserId.ToString(), user.Email, user.Roles);
        return new AuthResponseDto(user.UserId, user.Email, token, user.Roles);
    }
}
