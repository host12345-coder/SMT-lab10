using lab_10_PMS_API.Models;
using Microsoft.AspNetCore.Http;

namespace lab_10_PMS_API.Services
{
    public interface IProductService
    {
        Task<List<Product>> GetAllProductsAsync();
        Task<Product?> GetProductByIdAsync(int id);
        Task<Product> CreateProductAsync(Product product, IFormFile? photo);
        Task<Product?> UpdateProductAsync(int id, Product updatedProduct, IFormFile? photo);
        Task<bool> DeleteProductAsync(int id);
    }
}
