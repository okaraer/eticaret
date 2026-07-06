using ECommerce.Application.Abstractions.CurrentUser;
using ECommerce.Application.DTOs.Orders;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Orders.Queries.GetAll;

public sealed class GetOrdersQueryHandler : IRequestHandler<GetOrdersQuery, IReadOnlyList<OrderDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetOrdersQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public Task<IReadOnlyList<OrderDto>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
    {
        var orderQuery = _unitOfWork.Repository<Order>().Query();
        if (!_currentUserService.Roles.Contains("Admin", StringComparer.OrdinalIgnoreCase) &&
            Guid.TryParse(_currentUserService.UserId, out var userId))
        {
            orderQuery = orderQuery.Where(x => x.CustomerId == userId);
        }

        var orders = orderQuery.OrderByDescending(x => x.CreatedAt).ToList();
        if (orders.Count == 0)
        {
            return Task.FromResult<IReadOnlyList<OrderDto>>(Array.Empty<OrderDto>());
        }

        var orderIds = orders.Select(x => x.Id).ToList();
        var items = _unitOfWork.Repository<OrderItem>().Query().Where(x => orderIds.Contains(x.OrderId)).ToList();
        var productIds = items.Select(x => x.ProductId).Distinct().ToList();
        var productNames = _unitOfWork.Repository<Product>().Query().Where(x => productIds.Contains(x.Id)).Select(x => new { x.Id, x.Name }).ToList().ToDictionary(x => x.Id, x => x.Name);

        var result = orders.Select(order => new OrderDto(
            order.Id,
            order.CustomerId,
            order.TotalAmount,
            order.Status,
            order.CreatedAt,
            items.Where(i => i.OrderId == order.Id).Select(i => new OrderItemDto(
                i.ProductId,
                productNames.TryGetValue(i.ProductId, out var name) ? name : string.Empty,
                i.Quantity,
                i.UnitPrice,
                i.UnitPrice * i.Quantity)).ToList())).ToList();

        return Task.FromResult<IReadOnlyList<OrderDto>>(result);
    }
}
