using Ecommerce.Dao;
using Ecommerce.Dto.Request;
using Ecommerce.Dto.Response;
using Ecommerce.Entity;

namespace Ecommerce.Service;
    public class ProductService : IProductService
{
    public readonly AppDbContext _context;
    public ProductService(AppDbContext context) {
        _context = context;
    }
    public async Task<int> AddProduct(List<ProductRequest> pr)
    {
        foreach (var request in pr)
        {
            _context.Product.Add(new Product
            {
                Name = request.Name,
                Price = request.Price,
                Category = request.Category,
                StockQuantity = request.StockQuantity,
                CreatedAt = DateTime.UtcNow

            });
        }
        return await _context.SaveChangesAsync();


    }

    public async Task<bool> DeleteProduct(int id)
    {
        var product = await _context.Product.FindAsync(id);
        if (product == null) return false;
        _context.Product.Remove(product);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<ProductResponse?> GetProduct(int id)
    {
        var product = await _context.Product.FindAsync(id);
        if (product == null) return null;
        return new ProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            Category = product.Category

        };
    }

    public async Task<ProductResponse?> UpdateProduct(int id, ProductRequest pr)
    {
        var product = await _context.Product.FindAsync(id);
        if (product == null) return null;
        product.Name = pr.Name;
        product.Price = pr.Price;
        product.Category = pr.Category;
        product.StockQuantity = pr.StockQuantity;
        product.UpdatedAt = DateTime.UtcNow;

        _context.Product.Update(product);
        await _context.SaveChangesAsync();

        return new ProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            Category = product.Category

        };

    }
}

