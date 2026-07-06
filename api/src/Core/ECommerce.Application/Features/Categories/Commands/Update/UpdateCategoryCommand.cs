using ECommerce.Application.DTOs.Categories;
using MediatR;

namespace ECommerce.Application.Features.Categories.Commands.Update;

public sealed record UpdateCategoryCommand(
    Guid CategoryId,
    string Name,
    string? Description) : IRequest<CategoryDto>;
