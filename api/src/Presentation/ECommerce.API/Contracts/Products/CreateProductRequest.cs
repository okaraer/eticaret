namespace ECommerce.API.Contracts.Products;

public sealed record CreateProductRequest(
    string Name,
    string? Description,
    decimal Price,
    int StockQuantity,
    Guid CategoryId,
    string? ImageUrl);
