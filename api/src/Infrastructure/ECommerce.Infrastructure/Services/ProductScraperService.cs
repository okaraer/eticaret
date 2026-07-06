namespace ECommerce.Infrastructure.Services;

using HtmlAgilityPack;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;

public interface IProductScraperService
{
    Task<List<ScrapedProductDto>> ScrapeVatanBilgisayarProductsAsync(int productCount = 20);
}

public class ProductScraperService : IProductScraperService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ProductScraperService> _logger;

    public ProductScraperService(ILogger<ProductScraperService> logger)
    {
        _logger = logger;
        _httpClient = new HttpClient();
        _httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64)");
    }

    public async Task<List<ScrapedProductDto>> ScrapeVatanBilgisayarProductsAsync(int productCount = 20)
    {
        var products = new List<ScrapedProductDto>();
        var addedProductNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var visitedPages = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var pageQueue = new Queue<string>();

        const string startUrl = "https://www.vatanbilgisayar.com/vitrin-urunler";
        pageQueue.Enqueue(startUrl);

        try
        {
            while (pageQueue.Count > 0 && products.Count < productCount)
            {
                var pageUrl = pageQueue.Dequeue();
                if (!visitedPages.Add(pageUrl))
                {
                    continue;
                }

                var response = await _httpClient.GetAsync(pageUrl);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning($"Sayfa alýnamadý: {pageUrl}");
                    continue;
                }

                var html = await response.Content.ReadAsStringAsync();
                var doc = new HtmlDocument();
                doc.LoadHtml(html);

                var productNodes = FindProductNodes(doc);

                if (productNodes == null || productNodes.Count == 0)
                {
                    _logger.LogWarning($"Sayfada ürün düðümü bulunamadý: {pageUrl}");
                    continue;
                }

                _logger.LogInformation($"Sayfada {productNodes.Count} ürün bulundu: {pageUrl}");

                foreach (var node in productNodes)
                {
                    if (products.Count >= productCount)
                    {
                        break;
                    }

                    try
                    {
                        var product = await ExtractProductInfoAsync(node);
                        if (product == null || string.IsNullOrWhiteSpace(product.Name))
                        {
                            continue;
                        }

                        if (!addedProductNames.Add(product.Name.Trim()))
                        {
                            continue;
                        }

                        products.Add(product);
                        _logger.LogInformation($"? Ürün eklendi: {product.Name} | Kategori: {product.Category}");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning($"? Ürün parse hatasý: {ex.Message}");
                    }
                }

                foreach (var nextPage in ExtractPaginationUrls(doc))
                {
                    if (!visitedPages.Contains(nextPage))
                    {
                        pageQueue.Enqueue(nextPage);
                    }
                }
            }

            _logger.LogInformation($"Toplam scrape edilen ürün: {products.Count}");
        }
        catch (Exception ex)
        {
            _logger.LogError($"? Scraping hatasý: {ex.Message}");
        }

        return products;
    }

    private HtmlNodeCollection? FindProductNodes(HtmlDocument doc)
    {
        // Strategy 1: Vatan Bilgisayar specific - product-list-link (the actual container)
        var productNodes = doc.DocumentNode.SelectNodes("//a[@class='product-list-link']");
        _logger.LogInformation($"Strategy 1 (product-list-link): {productNodes?.Count ?? 0} ürün bulundu");

        if (productNodes == null || productNodes.Count == 0)
        {
            // Strategy 2: Try wrapper with product list
            productNodes = doc.DocumentNode.SelectNodes("//div[contains(@class, 'product-list')]//a[contains(@class, 'product')]");
            _logger.LogInformation($"Strategy 2 (product-list wrapper): {productNodes?.Count ?? 0} ürün bulundu");
        }

        if (productNodes == null || productNodes.Count == 0)
        {
            // Strategy 3: Direct product divs
            productNodes = doc.DocumentNode.SelectNodes("//div[@class='product-item']");
            _logger.LogInformation($"Strategy 3 (product-item div): {productNodes?.Count ?? 0} ürün bulundu");
        }

        if (productNodes == null || productNodes.Count == 0)
        {
            // Strategy 4: Article with product class
            productNodes = doc.DocumentNode.SelectNodes("//article[contains(@class, 'product')]");
            _logger.LogInformation($"Strategy 4 (article product): {productNodes?.Count ?? 0} ürün bulundu");
        }

        return productNodes;
    }

    private static IEnumerable<string> ExtractPaginationUrls(HtmlDocument doc)
    {
        var paginationNodes = doc.DocumentNode.SelectNodes("//a[contains(@href,'?page=') or contains(@href,'&page=') or contains(@class,'pagination')]");

        if (paginationNodes == null || paginationNodes.Count == 0)
        {
            yield break;
        }

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var node in paginationNodes)
        {
            var href = node.GetAttributeValue("href", string.Empty);
            var pageUrl = BuildProductUrl(href);

            if (string.IsNullOrWhiteSpace(pageUrl))
            {
                continue;
            }

            if (seen.Add(pageUrl))
            {
                yield return pageUrl;
            }
        }
    }

    private async Task<ScrapedProductDto?> ExtractProductInfoAsync(HtmlNode productNode)
    {
        var product = new ScrapedProductDto();

        try
        {
            // Ürün adý - product-list__product-name içindeki h3
            var nameNode = productNode.SelectSingleNode(".//div[@class='product-list__product-name']//h3") ??
                          productNode.SelectSingleNode(".//span[@class='product-list__product-name']") ??
                          productNode.SelectSingleNode(".//h3");
            product.Name = nameNode?.InnerText?.Trim() ?? "Bilinmeyen Ürün";
            // HTML entities'leri decode et
            product.Name = System.Net.WebUtility.HtmlDecode(product.Name);

            // Ürün açýklamasý (varsa)
            var descNode = productNode.SelectSingleNode(".//div[@class='product-list__content']") ??
                          productNode.SelectSingleNode(".//p[@class*='desc']");
            if (descNode != null)
            {
                product.Description = descNode.InnerText?.Trim();
                product.Description = System.Net.WebUtility.HtmlDecode(product.Description);
            }

            // Fiyat - product-list__price
            var priceNode = productNode.SelectSingleNode(".//div[@class='product-list__price']") ??
                           productNode.SelectSingleNode(".//span[@class='product-list__price']") ??
                           productNode.SelectSingleNode(".//div[contains(@class, 'price')]");

            if (priceNode != null)
            {
                var priceText = priceNode.InnerText?.Trim();
                if (!string.IsNullOrEmpty(priceText))
                {
                    // Fiyatý parse et (örn: "499,99 TL" -> 499.99)
                    priceText = Regex.Replace(priceText, @"[^\d,]", "");
                    priceText = priceText.Replace(".", "").Replace(",", ".");
                    if (decimal.TryParse(priceText, System.Globalization.CultureInfo.InvariantCulture, out var price))
                    {
                        product.Price = price;
                    }
                }
            }

            // Resim URL'si - lazyimg ile data-src attribute'ü
            var imgNode = productNode.SelectSingleNode(".//img[@class='lazyimg']") ??
                         productNode.SelectSingleNode(".//img");

            if (imgNode != null)
            {
                // data-src attribute'ünü kontrol et (lazy loading)
                product.ImageUrl = imgNode.GetAttributeValue("data-src", "") ?? 
                                  imgNode.GetAttributeValue("src", "");

                // Placeholder image'i atla
                if (!string.IsNullOrEmpty(product.ImageUrl) && 
                    !product.ImageUrl.Contains("placeHolder") &&
                    !product.ImageUrl.Contains("placeholder"))
                {
                    // Relative URL ise domain ekle
                    if (!product.ImageUrl.StartsWith("http"))
                    {
                        product.ImageUrl = $"https://cdn.vatanbilgisayar.com{product.ImageUrl}";
                    }
                }
                else
                {
                    product.ImageUrl = null;
                }
            }

            var productUrl = BuildProductUrl(productNode.GetAttributeValue("href", string.Empty));

            // Kategori bilgisi: önce listeden, yoksa URL'den, sonrasýnda detay sayfasýndan al
            product.Category = ExtractCategoryFromListNode(productNode)
                               ?? ExtractCategoryFromUrl(productUrl)
                               ?? await ExtractCategoryFromDetailPageAsync(productUrl)
                               ?? "Çevre Birimleri";

            _logger.LogDebug($"Ürün parse edildi: {product.Name} - {product.Price}TL - {product.Category}");

            return product;
        }
        catch (Exception ex)
        {
            _logger.LogWarning($"Ürün bilgisi çýkarma hatasý: {ex.Message}");
            return null;
        }
    }

    private static string? ExtractCategoryFromListNode(HtmlNode productNode)
    {
        var categoryNode = productNode.SelectSingleNode(".//span[contains(@class,'category')]") ??
                           productNode.SelectSingleNode(".//div[contains(@class,'category')]") ??
                           productNode.SelectSingleNode(".//*[@data-category]");

        var categoryText = categoryNode?.GetAttributeValue("data-category", null) ?? categoryNode?.InnerText;
        categoryText = System.Net.WebUtility.HtmlDecode(categoryText?.Trim());

        return string.IsNullOrWhiteSpace(categoryText) ? null : categoryText;
    }

    private static string? BuildProductUrl(string? href)
    {
        if (string.IsNullOrWhiteSpace(href))
        {
            return null;
        }

        if (Uri.TryCreate(href, UriKind.Absolute, out var absoluteUri))
        {
            return absoluteUri.ToString();
        }

        if (Uri.TryCreate(new Uri("https://www.vatanbilgisayar.com"), href, out var relativeUri))
        {
            return relativeUri.ToString();
        }

        return null;
    }

    private static string? ExtractCategoryFromUrl(string? productUrl)
    {
        if (string.IsNullOrWhiteSpace(productUrl) || !Uri.TryCreate(productUrl, UriKind.Absolute, out var uri))
        {
            return null;
        }

        var segments = uri.AbsolutePath
            .Split('/', StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToList();

        if (segments.Count < 2)
        {
            return null;
        }

        var rawCategory = segments[0].Replace("-", " ");
        var category = Regex.Replace(rawCategory, @"\s+", " ").Trim();

        if (string.IsNullOrWhiteSpace(category))
        {
            return null;
        }

        return System.Globalization.CultureInfo.GetCultureInfo("tr-TR").TextInfo.ToTitleCase(category.ToLowerInvariant());
    }

    private async Task<string?> ExtractCategoryFromDetailPageAsync(string? productUrl)
    {
        if (string.IsNullOrWhiteSpace(productUrl))
        {
            return null;
        }

        try
        {
            var response = await _httpClient.GetAsync(productUrl);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var html = await response.Content.ReadAsStringAsync();
            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            var categoryNode = doc.DocumentNode.SelectSingleNode("//ol[contains(@class,'breadcrumb')]//li[last()-1]//a") ??
                               doc.DocumentNode.SelectSingleNode("//ul[contains(@class,'breadcrumb')]//li[last()-1]//a") ??
                               doc.DocumentNode.SelectSingleNode("//a[contains(@href,'/kategori')]");

            var category = categoryNode?.InnerText?.Trim();
            category = System.Net.WebUtility.HtmlDecode(category);

            return string.IsNullOrWhiteSpace(category) ? null : category;
        }
        catch
        {
            return null;
        }
    }
}

public record ScrapedProductDto
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string? ImageUrl { get; set; }
    public string? Category { get; set; }
}
