using ECommerce.Application.DTOs.Categories;
using MediatR;

namespace ECommerce.Application.Features.Categories.Commands.Create;

public sealed record CreateCategoryCommand(
    string Name,
    string? Description) : IRequest<CategoryDto>;
