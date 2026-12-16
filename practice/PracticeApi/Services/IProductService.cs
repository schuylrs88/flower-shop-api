using PracticeApi.Contracts;

namespace PracticeApi.Services;

public interface IProductService
{
    IEnumerable<Product> GetAll();
    Product? GetById(int id);
    Product Create(CreateProductRequest req);
    Product? Update(int id, UpdateProductRequest req);
    bool Delete(int id);

    (Product? product, string? error, bool conflict) Buy(int id, int quantity);
    ProductStats GetStats();
}