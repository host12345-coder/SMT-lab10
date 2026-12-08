using lab_10_PMS_API.Data;
using lab_10_PMS_API.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace lab_10_PMS_API.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ProductService(
            AppDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: all products
        public async Task<List<Product>> GetAllProductsAsync() =>
            await _context.Products.ToListAsync();

        // GET: product by id
        public async Task<Product?> GetProductByIdAsync(int id) =>
            await _context.Products.FindAsync(id);

        // POST: create product
        public async Task<Product> CreateProductAsync(Product product, IFormFile? photo)
        {
            if (photo == null || photo.Length == 0)
                throw new ArgumentException("Product image is required");

            string? imageError = ValidateImage(photo);

            if (imageError != null)
                throw new ArgumentException(imageError);

            product.Image = await SaveImage(photo);

            _context.Products.Add(product);

            await _context.SaveChangesAsync();

            return product;
        }

        // PUT: update product
        public async Task<Product?> UpdateProductAsync(
            int id,
            Product updatedProduct,
            IFormFile? photo)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return null;

            if (photo != null)
            {
                string? imageError = ValidateImage(photo);

                if (imageError != null)
                    throw new ArgumentException(imageError);

                string oldImage = product.Image;

                product.Image = await SaveImage(photo);

                DeleteImage(oldImage);
            }

            product.Title = updatedProduct.Title;
            product.Description = updatedProduct.Description;
            product.Price = updatedProduct.Price;
            product.Quantity = updatedProduct.Quantity;
            product.Status = updatedProduct.Status;

            await _context.SaveChangesAsync();

            return product;
        }

        // DELETE: delete product
        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return false;

            DeleteImage(product.Image);

            _context.Products.Remove(product);

            await _context.SaveChangesAsync();

            return true;
        }

        // Image validation
        private static string? ValidateImage(IFormFile photo)
        {
            var allowedExtensions = new[]
            {
                ".jpg", ".jpeg", ".png", ".webp"
            };

            string extension =
                Path.GetExtension(photo.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
                return "Only JPG, JPEG, PNG and WEBP images are allowed.";

            if (photo.Length > 5 * 1024 * 1024)
                return "Maximum image size is 5 MB.";

            if (photo.Length == 0)
                return "Empty image is not allowed.";

            return null;
        }

        // Save image
        private async Task<string> SaveImage(IFormFile photo)
        {
            string folder = Path.Combine(
                _environment.WebRootPath ??
                Path.Combine(_environment.ContentRootPath, "wwwroot"),
                "uploads"
            );

            Directory.CreateDirectory(folder);

            string fileName = Guid.NewGuid().ToString()
                + Path.GetExtension(photo.FileName).ToLowerInvariant();

            string filePath = Path.Combine(folder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await photo.CopyToAsync(stream);
            }

            return "/uploads/" + fileName;
        }

        // Delete image
        private void DeleteImage(string image)
        {
            if (string.IsNullOrWhiteSpace(image))
                return;

            string fileName = Path.GetFileName(image);

            string filePath = Path.Combine(
                _environment.WebRootPath ??
                Path.Combine(_environment.ContentRootPath, "wwwroot"),
                "uploads",
                fileName
            );

            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);
        }
    }
}
