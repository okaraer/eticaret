using ECommerce.Application.Abstractions.Identity;
using ECommerce.Application.Abstractions.Security;
using ECommerce.Application.Features.Auth.Commands.Login;
using FluentAssertions;
using Moq;

namespace ECommerce.UnitTests.Features.Auth;

public sealed class LoginCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnAuthResponse_WhenCredentialsAreValid()
    {
        var userId = Guid.NewGuid();
        var roles = new List<string> { "Customer" };
        var authUser = new AuthUserResult(userId, "user@test.com", roles);

        var identityService = new Mock<IIdentityService>();
        identityService
            .Setup(x => x.ValidateUserAsync("user@test.com", "P@ssw0rd", It.IsAny<CancellationToken>()))
            .ReturnsAsync(authUser);

        var tokenService = new Mock<ITokenService>();
        tokenService
            .Setup(x => x.GenerateAccessToken(userId.ToString(), authUser.Email, authUser.Roles))
            .Returns("jwt-token");

        var handler = new LoginCommandHandler(identityService.Object, tokenService.Object);
        var command = new LoginCommand("user@test.com", "P@ssw0rd");

        var result = await handler.Handle(command, CancellationToken.None);

        result.UserId.Should().Be(userId);
        result.Email.Should().Be(authUser.Email);
        result.AccessToken.Should().Be("jwt-token");
        result.Roles.Should().BeEquivalentTo(roles);
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenCredentialsAreInvalid()
    {
        var identityService = new Mock<IIdentityService>();
        identityService
            .Setup(x => x.ValidateUserAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AuthUserResult?)null);

        var tokenService = new Mock<ITokenService>();
        var handler = new LoginCommandHandler(identityService.Object, tokenService.Object);

        var act = async () => await handler.Handle(new LoginCommand("invalid@test.com", "wrong"), CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>();
        tokenService.Verify(x => x.GenerateAccessToken(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<IEnumerable<string>>()), Times.Never);
    }
}
