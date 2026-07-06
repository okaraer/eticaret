using ECommerce.Domain.Enums;
using FluentValidation;

namespace ECommerce.Application.Features.Orders.Commands.UpdateStatus;

public sealed class UpdateOrderStatusCommandValidator : AbstractValidator<UpdateOrderStatusCommand>
{
    public UpdateOrderStatusCommandValidator()
    {
        RuleFor(x => x.OrderId)
            .NotEmpty();

        RuleFor(x => x.Status)
            .Must(status => Enum.IsDefined(typeof(OrderStatus), status))
            .WithMessage("Invalid order status.");
    }
}
