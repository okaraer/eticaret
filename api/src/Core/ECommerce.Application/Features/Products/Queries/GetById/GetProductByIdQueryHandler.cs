using ECommerce.Application.DTOs.Products;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Products.Queries.GetById;

public sealed class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductDto?>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetProductByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public Task<ProductDto?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = _unitOfWork.Repository<Product>().Query().FirstOrDefault(x => x.Id == request.ProductId);
        if (product is null)
        {
            return Task.FromResult<ProductDto?>(null);
        }

        var categoryName = _unitOfWork.Repository<Category>().Query()
            .Where(x => x.Id == product.CategoryId)
            .Select(x => x.Name)
            .FirstOrDefault();

        return Task.FromResult<ProductDto?>(new ProductDto(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            product.StockQuantity,
            product.CategoryId,
            categoryName,
            product.ImageUrl));
    }
}
