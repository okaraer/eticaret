using ECommerce.Application.DTOs.Orders;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Orders.Commands.UpdateStatus;

public sealed class UpdateOrderStatusCommandHandler : IRequestHandler<UpdateOrderStatusCommand, OrderDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateOrderStatusCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<OrderDto> Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Repository<Order>().GetByIdAsync(request.OrderId, cancellationToken);
        if (order is null)
        {
            throw UserFriendlyException.NotFound("Sipariþ bulunamadý.");
        }

        order.Status = request.Status;

        _unitOfWork.Repository<Order>().Update(order);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var items = _unitOfWork.Repository<OrderItem>()
            .Query()
            .Where(x => x.OrderId == order.Id)
            .ToList();

        var productIds = items.Select(x => x.ProductId).Distinct().ToList();
        var products = _unitOfWork.Repository<Product>()
            .Query()
            .Where(x => productIds.Contains(x.Id))
            .ToDictionary(x => x.Id, x => x.Name);

        return new OrderDto(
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
    }
}
