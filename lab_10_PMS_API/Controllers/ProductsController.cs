using lab_10_PMS_API.Models;
using lab_10_PMS_API.Services;
using Microsoft.AspNetCore.Mvc;

namespace lab_10_PMS_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        // GET: api/products
        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _productService.GetAllProductsAsync();
            return Ok(products);
        }

        // GET: api/products/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);

            if (product == null)
                return NotFound("Product not found");

            return Ok(product);
        }

        // POST: api/products
        [HttpPost]
        public async Task<IActionResult> CreateProduct(
            [FromForm] Product product,
            IFormFile? photo)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var created = await _productService.CreateProductAsync(product, photo);

                return CreatedAtAction(
                    nameof(GetProduct),
                    new { id = created.Id },
                    created
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/products/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(
            int id,
            [FromForm] Product updatedProduct,
            IFormFile? photo)
        {
            var existing = await _productService.GetProductByIdAsync(id);

            if (existing == null)
                return NotFound("Product not found");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updated = await _productService.UpdateProductAsync(id, updatedProduct, photo);
                return Ok(updated);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/products/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var deleted = await _productService.DeleteProductAsync(id);

            if (!deleted)
                return NotFound("Product not found");

            return Ok("Product deleted successfully");
        }
    }
}
