using Ecommerce.Dto.Request;
using Ecommerce.Dto.Response;
using Ecommerce.Entity;

namespace Ecommerce.Service;
    public interface IProductService
    {
    public  Task<int> AddProduct(List<ProductRequest> pr);
    public Task<ProductResponse?> UpdateProduct(int id,ProductRequest pr);
    public Task<bool> DeleteProduct(int id);  
    public Task<ProductResponse?> GetProduct(int id);
    }

