using ECommerce.Application.Features.Auth.Commands.Login;
using FluentAssertions;

namespace ECommerce.UnitTests.Features.Auth;

public sealed class LoginCommandValidatorTests
{
    [Fact]
    public void Validate_ShouldHaveErrors_WhenEmailAndPasswordAreInvalid()
    {
        var validator = new LoginCommandValidator();
        var command = new LoginCommand("not-an-email", string.Empty);

        var result = validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == nameof(LoginCommand.Email));
        result.Errors.Should().Contain(x => x.PropertyName == nameof(LoginCommand.Password));
    }
}
