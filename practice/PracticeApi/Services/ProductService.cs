using PracticeApi.Contracts;

namespace PracticeApi.Services;

public class ProductService : IProductService
{
    private readonly List<Product> _products = new()
    {
        new(1, "Роза красная", 150.00m, 50),
        new(2, "Гвоздика", 40.00m, 100),
        new(3, "Упаковка", 70.00m, 30)
    };
    private int _nextId = 4;

    public IEnumerable<Product> GetAll() => _products;

    public Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

    public Product Create(CreateProductRequest req)
    {
        var product = new Product(_nextId++, req.Name.Trim(), req.Price, req.Stock);
        _products.Add(product);
        return product;
    }

    public Product? Update(int id, UpdateProductRequest req)
    {
        var index = _products.FindIndex(p => p.Id == id);
        if (index < 0) return null;

        var updated = new Product(id, req.Name.Trim(), req.Price, req.Stock);
        _products[index] = updated;
        return updated;
    }

    public bool Delete(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product is null) return false;
        _products.Remove(product);
        return true;
    }

    public (Product? product, string? error, bool conflict) Buy(int id, int quantity)
    {
        if (quantity <= 0)
            return (null, "Количество должно быть больше 0", false);

        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product is null)
            return (null, null, false); // 404

        if (quantity > product.Stock)
            return (null, "Недостаточно товара на складе", true); // 409

        var updated = product with { Stock = product.Stock - quantity };
        var index = _products.FindIndex(p => p.Id == id);
        _products[index] = updated;
        return (updated, null, false);
    }

    public ProductStats GetStats()
    {
        if (_products.Count == 0)
            return new ProductStats(0, 0, 0, 0);

        return new ProductStats(
            _products.Count,
            _products.Sum(p => p.Stock),
            Math.Round(_products.Average(p => p.Price), 2),
            _products.Max(p => p.Price));
    }
}