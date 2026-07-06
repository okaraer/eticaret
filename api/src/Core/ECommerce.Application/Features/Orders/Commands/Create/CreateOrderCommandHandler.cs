using ECommerce.Application.Abstractions.CurrentUser;
using ECommerce.Application.DTOs.Orders;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Orders.Commands.Create;

public sealed class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, OrderDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public CreateOrderCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<OrderDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        if (request.Items.Count == 0)
        {
            throw UserFriendlyException.BadRequest("Sipariþ en az bir ürün içermelidir.");
        }

        if (!Guid.TryParse(_currentUserService.UserId, out var customerId))
        {
            throw UserFriendlyException.BadRequest("Geçerli kullanýcý bilgisi bulunamadý.");
        }

        var productIds = request.Items.Select(x => x.ProductId).Distinct().ToList();
        var productRepository = _unitOfWork.Repository<Product>();
        var products = productRepository.Query()
            .Where(x => productIds.Contains(x.Id))
            .ToList();

        if (products.Count != productIds.Count)
        {
            throw UserFriendlyException.BadRequest("Sipariþte bulunan bazý ürünler bulunamadý.");
        }

        var order = new Order
        {
            CustomerId = customerId,
            Status = Domain.Enums.OrderStatus.Pending
        };

        decimal totalAmount = 0m;

        foreach (var item in request.Items)
        {
            if (item.Quantity <= 0)
            {
                throw UserFriendlyException.BadRequest("Ürün miktarý sýfýrdan büyük olmalýdýr.");
            }

            var product = products.First(x => x.Id == item.ProductId);
            if (product.StockQuantity < item.Quantity)
            {
                throw UserFriendlyException.BadRequest($"{product.Name} için yeterli stok yok.");
            }

            var unitPrice = product.Price;
            order.Items.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitPrice = unitPrice
            });

            totalAmount += unitPrice * item.Quantity;
            product.StockQuantity -= item.Quantity;
            productRepository.Update(product);
        }

        order.TotalAmount = totalAmount;

        await _unitOfWork.Repository<Order>().AddAsync(order, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var productLookup = products.ToDictionary(x => x.Id, x => x.Name);
        return new OrderDto(
            order.Id,
            order.CustomerId,
            order.TotalAmount,
            order.Status,
            order.CreatedAt,
            order.Items.Select(x => new OrderItemDto(
                x.ProductId,
                productLookup.TryGetValue(x.ProductId, out var name) ? name : string.Empty,
                x.Quantity,
                x.UnitPrice,
                x.UnitPrice * x.Quantity)).ToList());
    }
}
