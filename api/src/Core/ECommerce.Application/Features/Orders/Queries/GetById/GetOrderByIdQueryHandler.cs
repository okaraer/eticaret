using ECommerce.Application.DTOs.Orders;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Orders.Queries.GetById;

public sealed class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderDto?>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetOrderByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public Task<OrderDto?> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = _unitOfWork.Repository<Order>()
            .Query()
            .FirstOrDefault(x => x.Id == request.OrderId);

        if (order is null)
        {
            return Task.FromResult<OrderDto?>(null);
        }

        var items = _unitOfWork.Repository<OrderItem>()
            .Query()
            .Where(x => x.OrderId == order.Id)
            .ToList();

        var productIds = items.Select(x => x.ProductId).Distinct().ToList();
        var products = _unitOfWork.Repository<Product>()
            .Query()
            .Where(x => productIds.Contains(x.Id))
            .ToList()
            .ToDictionary(x => x.Id, x => x.Name);

        var dto = new OrderDto(
            order.Id,
            order.CustomerId,
            order.TotalAmount,
            order.Status,
            order.CreatedAt,
            items.Select(x => new OrderItemDto(
                x.ProductId,
                products.TryGetValue(x.ProductId, out var name) ? name : string.Empty,
                x.Quantity,
                x.UnitPrice,
                x.UnitPrice * x.Quantity)).ToList());

        return Task.FromResult<OrderDto?>(dto);
    }
}
