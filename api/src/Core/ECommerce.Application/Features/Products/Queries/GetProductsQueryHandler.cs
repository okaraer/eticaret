using ECommerce.Application.Common;
using ECommerce.Application.DTOs.Products;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Products.Queries;

public sealed class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, PagedResult<ProductDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetProductsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public Task<PagedResult<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var query = _unitOfWork.Repository<Product>()
            .Query();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            query = query.Where(x => x.Name.ToLower().Contains(search) || (x.Description != null && x.Description.ToLower().Contains(search)));
        }

        if (request.CategoryId.HasValue)
        {
            query = query.Where(x => x.CategoryId == request.CategoryId.Value);
        }

        query = request.SortBy?.ToLower() switch
        {
            "price" when request.SortDescending => query.OrderByDescending(x => x.Price),
            "price" => query.OrderBy(x => x.Price),
            "name" when request.SortDescending => query.OrderByDescending(x => x.Name),
            "name" => query.OrderBy(x => x.Name),
            _ when request.SortDescending => query.OrderByDescending(x => x.CreatedAt),
            _ => query.OrderBy(x => x.CreatedAt)
        };

        var totalCount = query.Count();
        var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
        var pageSize = request.PageSize < 1 ? 10 : request.PageSize;

        var products = query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var categoryIds = products.Select(x => x.CategoryId).Distinct().ToList();
        var categories = _unitOfWork.Repository<Category>()
            .Query()
            .Where(x => categoryIds.Contains(x.Id))
            .Select(x => new { x.Id, x.Name })
            .ToList()
            .ToDictionary(x => x.Id, x => x.Name);

        var items = products.Select(x => new ProductDto(
            x.Id,
            x.Name,
            x.Description,
            x.Price,
            x.StockQuantity,
            x.CategoryId,
            categories.TryGetValue(x.CategoryId, out var categoryName) ? categoryName : null,
            x.ImageUrl)).ToList();

        return Task.FromResult(PagedResult<ProductDto>.Create(items, pageNumber, pageSize, totalCount));
    }
}
