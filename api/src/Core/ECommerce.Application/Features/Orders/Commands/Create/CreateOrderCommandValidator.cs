using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using FluentValidation;

namespace ECommerce.Application.Features.Orders.Commands.Create;

public sealed class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateOrderCommandValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(x => x.Items)
            .NotEmpty()
            .WithMessage("Sipariþ en az bir ürün içermelidir.");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(x => x.ProductId)
                .NotEmpty();

            item.RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage("Ürün miktarý sýfýrdan büyük olmalýdýr.");
        });

        RuleFor(x => x)
            .CustomAsync(ValidateStockAvailabilityAsync);
    }

    private Task ValidateStockAvailabilityAsync(
        CreateOrderCommand command,
        ValidationContext<CreateOrderCommand> context,
        CancellationToken cancellationToken)
    {
        if (command.Items.Count == 0)
        {
            return Task.CompletedTask;
        }

        var requestedQuantities = command.Items
            .GroupBy(x => x.ProductId)
            .ToDictionary(g => g.Key, g => g.Sum(i => i.Quantity));

        var productIds = requestedQuantities.Keys.ToList();
        var products = _unitOfWork.Repository<Product>()
            .Query()
            .Where(x => productIds.Contains(x.Id))
            .Select(x => new { x.Id, x.Name, x.StockQuantity })
            .ToList();

        if (products.Count != productIds.Count)
        {
            context.AddFailure("Items", "Sipariste bulunan bazi urunler bulunamadi.");
            return Task.CompletedTask;
        }

        foreach (var product in products)
        {
            var requestedQuantity = requestedQuantities[product.Id];

            if (product.StockQuantity <= 0)
            {
                context.AddFailure("Items", $"{product.Name} stokta bulunmuyor.");
                continue;
            }

            if (product.StockQuantity < requestedQuantity)
            {
                context.AddFailure("Items", $"{product.Name} icin yeterli stok yok. Mevcut stok: {product.StockQuantity}.");
            }
        }

        return Task.CompletedTask;
    }
}
