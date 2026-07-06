using MediatR;

namespace ECommerce.Application.Features.Categories.Commands.Delete;

public sealed record DeleteCategoryCommand(Guid CategoryId) : IRequest;
