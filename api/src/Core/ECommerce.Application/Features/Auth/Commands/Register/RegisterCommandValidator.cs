using FluentValidation;

namespace ECommerce.Application.Features.Auth.Commands.Register;

public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("E-posta adresi boþ olamaz.")
            .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Þifre boþ olamaz.")
            .MinimumLength(8).WithMessage("Þifre en az 8 karakter olmalýdýr.")
            .Matches("[A-Z]").WithMessage("Þifre en az bir büyük harf içermelidir.")
            .Matches("[a-z]").WithMessage("Þifre en az bir küçük harf içermelidir.")
            .Matches("[0-9]").WithMessage("Þifre en az bir rakam içermelidir.")
            .Matches("[^a-zA-Z0-9]").WithMessage("Þifre en az bir özel karakter içermelidir.");

        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100).WithMessage("Ad boþ olamaz ve 100 karakteri geçemez.");
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100).WithMessage("Soyad boþ olamaz ve 100 karakteri geçemez.");
    }
}
