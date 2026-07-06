using ECommerce.Application.DTOs.Products;
using MediatR;

namespace ECommerce.Application.Features.Products.Queries.GetById;

public sealed record GetProductByIdQuery(Guid ProductId) : IRequest<ProductDto?>;
