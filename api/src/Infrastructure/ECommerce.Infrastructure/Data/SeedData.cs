using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Persistence;
using ECommerce.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ECommerce.Infrastructure.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider, string contentRootPath = "")
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser<Guid>>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var scraperService = scope.ServiceProvider.GetRequiredService<IProductScraperService>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<AppDbContext>>();

        await context.Database.MigrateAsync();
        await SeedRolesAsync(roleManager, logger);
        await SeedAdminUserAsync(userManager, logger);
        await SeedCategoriesAndProductsAsync(context, scraperService, logger);
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole<Guid>> roleManager, ILogger logger)
    {
        foreach (var role in new[] { "Admin", "Customer" })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole<Guid>(role));
                logger.LogInformation($"Role oluþturuldu: {role}");
            }
        }
    }

    private static async Task SeedAdminUserAsync(UserManager<IdentityUser<Guid>> userManager, ILogger logger)
    {
        const string adminEmail = "admin@eticaret.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser is null)
        {
            adminUser = new IdentityUser<Guid>
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(adminUser, "Admin123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
                logger.LogInformation("Admin kullanýcýsý oluþturuldu");
            }
        }
    }

    private static async Task SeedCategoriesAndProductsAsync(
        AppDbContext context, 
        IProductScraperService scraperService,
        ILogger logger)
    {
        var seedCategories = new[]
        {
            (Name: "Dizüstü Bilgisayar", Description: "Dizüstü bilgisayar ve notebook modelleri"),
            (Name: "Akýllý Telefon", Description: "Akýllý telefon ve mobil cihazlar"),
            (Name: "Monitör", Description: "Masaüstü monitör ve ekran çözümleri"),
            (Name: "Oyuncu Ekipmanlarý", Description: "Oyuncu odaklý aksesuar ve donanýmlar"),
            (Name: "Çevre Birimleri", Description: "Bilgisayar çevre birimleri ve aksesuarlarý")
        };

        var existingCategories = await context.Categories.ToListAsync();

        foreach (var seedCategory in seedCategories)
        {
            var category = existingCategories.FirstOrDefault(x => x.Name == seedCategory.Name);
            if (category is null)
            {
                category = new Category
                {
                    Name = seedCategory.Name,
                    Description = seedCategory.Description
                };

                context.Categories.Add(category);
                existingCategories.Add(category);
                logger.LogInformation($"Yeni kategori eklendi: {seedCategory.Name}");
            }
        }

        // Sadece yeni kategori eklendiyse kaydet
        if (context.ChangeTracker.HasChanges())
        {
            await context.SaveChangesAsync();
        }

        // Mevcut ürün sayýsýný kontrol et - Eðer yeterli ürün varsa seed yapma
        var existingProductCount = await context.Products.CountAsync();
        if (existingProductCount >= 20)
        {
            logger.LogInformation($"Veritabanýnda zaten {existingProductCount} ürün mevcut. Seed iþlemi atlanýyor.");
            return;
        }

        var categoryByName = existingCategories
            .GroupBy(x => x.Name, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => x.First().Id, StringComparer.OrdinalIgnoreCase);

        // Vatanbilgisayar'dan ürünleri scrape et
        logger.LogInformation("Vatanbilgisayar'dan ürünler alýnýyor...");
        var scrapedProducts = await scraperService.ScrapeVatanBilgisayarProductsAsync(20);

        logger.LogInformation($"Scraper'dan {scrapedProducts.Count} ürün alýndý");

        if (scrapedProducts.Count < 20)
        {
            logger.LogWarning($"Yeterli ürün alýnamadý ({scrapedProducts.Count}/20). Ekstra fallback ürünler ekleniyor...");
            // Fallback: Eksik kýsým için örnek ürünler
            var fallbackProducts = GetFallbackProducts();
            scrapedProducts.AddRange(fallbackProducts.Take(20 - scrapedProducts.Count));
        }

        logger.LogInformation($"Toplam {scrapedProducts.Count} ürün (scraped + fallback) kullanýlacak");

        var existingProducts = await context.Products.ToListAsync();
        int addedProductCount = 0;

        foreach (var scrapedProduct in scrapedProducts.Take(20)) // Ýlk 20 ürün
        {
            var categoryName = string.IsNullOrWhiteSpace(scrapedProduct.Category)
                ? "Çevre Birimleri"
                : scrapedProduct.Category.Trim();

            if (!categoryByName.TryGetValue(categoryName, out var categoryId))
            {
                var newCategory = new Category
                {
                    Name = categoryName,
                    Description = $"Scraper'dan alýnan kategori: {categoryName}"
                };

                context.Categories.Add(newCategory);
                await context.SaveChangesAsync();

                categoryId = newCategory.Id;
                categoryByName[categoryName] = categoryId;
                logger.LogInformation($"Yeni kategori eklendi: {categoryName}");
            }

            var product = existingProducts.FirstOrDefault(x => x.Name == scrapedProduct.Name);

            if (product is null)
            {
                product = new Product
                {
                    Name = scrapedProduct.Name,
                    Description = scrapedProduct.Description,
                    Price = scrapedProduct.Price > 0 ? scrapedProduct.Price : 99.99m,
                    StockQuantity = new Random().Next(5, 100),
                    CategoryId = categoryId,
                    ImageUrl = scrapedProduct.ImageUrl 
                };

                context.Products.Add(product);
                addedProductCount++;
                logger.LogInformation($"Ürün eklendi: {product.Name} - {product.ImageUrl} | Kategori: {categoryName}");
            }
        }

        if (addedProductCount > 0)
        {
            await context.SaveChangesAsync();
            logger.LogInformation($"SeedData tamamlandý! {addedProductCount} yeni ürün eklendi.");
        }
        else
        {
            logger.LogInformation("SeedData tamamlandý! Eklenecek yeni ürün bulunamadý.");
        }
    }

    private static List<ScrapedProductDto> GetFallbackProducts()
    {
        return new List<ScrapedProductDto>
        {
            new() { Name = "Kablosuz Fare", Description = "Ergonomik kablosuz fare", Price = 149.99m, Category = "Çevre Birimleri", ImageUrl = "https://via.placeholder.com/300x300?text=Kablosuz+Fare" },
            new() { Name = "Mekanik Klavye", Description = "RGB mekanik klavye", Price = 399.99m, Category = "Çevre Birimleri", ImageUrl = "https://via.placeholder.com/300x300?text=Mekanik+Klavye" },
            new() { Name = "USB Kulaklýk", Description = "Stereo USB kulaklýk", Price = 199.99m, Category = "Çevre Birimleri", ImageUrl = "https://via.placeholder.com/300x300?text=USB+Kulaklýk" },
            new() { Name = "Web Kamerasý", Description = "1080p Full HD web kamerasý", Price = 249.99m, Category = "Çevre Birimleri", ImageUrl = "https://via.placeholder.com/300x300?text=Web+Kamerasý" },
            new() { Name = "Mouse Pad", Description = "Geniþ oyuncu mouse pad", Price = 79.99m, Category = "Çevre Birimleri", ImageUrl = "https://via.placeholder.com/300x300?text=Mouse+Pad" },
        };
    }
}
