using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Osp.Extensions;
using Osp.Models.DTO;
using Osp.Services;

namespace Osp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        // Create product - accessible to Seller and Admin
        [HttpPost]
        [Authorize(Roles = "Seller,Admin")]
        public async Task<ActionResult<ProductResponseDto>> CreateProduct(
        [FromBody] CreateProductDto dto)
        {
            var sellerId = User.GetUserId();

            var product = await _productService.CreateProductAsync(dto, sellerId);

            return CreatedAtAction(
                nameof(GetProductById),
                new { id = product.Id },
                product);
        }

        // Get product by ID - accessible to all users
        [AllowAnonymous] 
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ProductResponseDto>> GetProductById(Guid id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }

        // Delete product - accessible to Seller and Admin
        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Seller,Admin")]
        public async Task<IActionResult> DeleteProduct(Guid id)
        {
            var userId = User.GetUserId();
            var userRole = User.GetUserRole();

            await _productService.DeleteProductAsync(id, userId, userRole);

            return NoContent();
        }

        // Update product - accessible to Seller and Admin
        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Seller,Admin")]
        public async Task<ActionResult<ProductResponseDto>> UpdateProduct(
             Guid Id, [FromBody] UpdateProductDto productDto)
        {
            var userId = User.GetUserId();
            var userRole = User.GetUserRole();

            var result = await _productService.UpdateProductAsync(Id, productDto, userId, userRole);

            return Ok(result);
        }

        // Get all active products - accessible to all users
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _productService.GetActiveProductsAsync();
            return Ok(products);
        }

        // Get products for the logged-in seller
        [HttpGet("seller")]
        [Authorize(Roles = "Seller")]
        public async Task<IActionResult> GetProductsBySeller()
        {
            var userId = User.GetUserId();

            var products = await _productService.GetSellerProductsAsync(userId);
            return Ok(products);
        }
    }
}
