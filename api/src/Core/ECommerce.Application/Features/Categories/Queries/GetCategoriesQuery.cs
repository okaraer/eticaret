using ECommerce.Application.DTOs.Categories;
using MediatR;

namespace ECommerce.Application.Features.Categories.Queries;

public sealed record GetCategoriesQuery() : IRequest<IReadOnlyList<CategoryDto>>;
