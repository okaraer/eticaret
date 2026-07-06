using MediatR;

namespace ECommerce.Application.Features.Products.Commands.Delete;

public sealed record DeleteProductCommand(Guid ProductId) : IRequest;
