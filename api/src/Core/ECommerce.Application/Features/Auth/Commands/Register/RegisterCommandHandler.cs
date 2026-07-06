using ECommerce.Application.Abstractions.Identity;
using ECommerce.Application.Abstractions.Security;
using ECommerce.Application.DTOs.Auth;
using MediatR;

namespace ECommerce.Application.Features.Auth.Commands.Register;

public sealed class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponseDto>
{
    private readonly IIdentityService _identityService;
    private readonly ITokenService _tokenService;

    public RegisterCommandHandler(IIdentityService identityService, ITokenService tokenService)
    {
        _identityService = identityService;
        _tokenService = tokenService;
    }

    public async Task<AuthResponseDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var user = await _identityService.CreateUserAsync(request.Email, request.Password, request.FirstName, request.LastName, cancellationToken: cancellationToken);
        var token = _tokenService.GenerateAccessToken(user.UserId.ToString(), user.Email, user.Roles);
        return new AuthResponseDto(user.UserId, user.Email, token, user.Roles);
    }
}
