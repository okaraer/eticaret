namespace ECommerce.Application.DTOs.Products;

public sealed record ProductDto(
    Guid Id,
    string Name,
    string? Description,
    decimal Price,
    int StockQuantity,
    Guid CategoryId,
    string? CategoryName,
    string? ImageUrl);
