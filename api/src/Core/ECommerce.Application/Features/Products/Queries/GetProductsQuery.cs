using ECommerce.Application.Common;
using ECommerce.Application.DTOs.Products;
using MediatR;

namespace ECommerce.Application.Features.Products.Queries;

public sealed record GetProductsQuery(
    int PageNumber = 1,
    int PageSize = 10,
    string? Search = null,
    Guid? CategoryId = null,
    string? SortBy = null,
    bool SortDescending = false) : IRequest<PagedResult<ProductDto>>;
