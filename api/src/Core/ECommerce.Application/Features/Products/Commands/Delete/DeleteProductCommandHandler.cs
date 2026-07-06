using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Products.Commands.Delete;

public sealed class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteProductCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _unitOfWork.Repository<Product>().GetByIdAsync(request.ProductId, cancellationToken);
        if (product is null)
        {
            throw UserFriendlyException.NotFound("Ürün bulunamadý.");
        }

        var hasAnyOrderItem = _unitOfWork.Repository<OrderItem>()
            .Query()
            .Any(x => x.ProductId == request.ProductId);

        if (hasAnyOrderItem)
        {
            throw UserFriendlyException.BadRequest("Bu ürun sipariþlerde kullanildiði için silinemez.");
        }

        _unitOfWork.Repository<Product>().Remove(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
