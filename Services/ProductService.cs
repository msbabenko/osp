using Microsoft.EntityFrameworkCore;
using Osp.Models;
using Osp.Models.DTO;
using Osp.Repositories;
using System.Data;

namespace Osp.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepo _productRepo;
        public ProductService(IProductRepo productRepo)
        {
            _productRepo = productRepo;
        }
        public async Task<ProductResponseDto> CreateProductAsync(CreateProductDto dto, Guid sellerId)
        {
            var productCode = await GenerateUniqueProductCodeAsync(dto.Category);

            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                StockQuantity = dto.Stock,
                SellerId = sellerId,
                CreatedAt = DateTime.UtcNow,
                ProductCode = productCode,
                Category = dto.Category,
                IsActive = true

            };

            await _productRepo.AddProductAsync(product);

            return MapToResponseDto(product);
        }

        private async Task<string> GenerateUniqueProductCodeAsync(ProductCategory category)
        {
            string prefix = category.ToString().Substring(0, 4).ToUpper(); // перші 4 літери категорії
            string productCode;
            int attempts = 0;

            do
            {
                attempts++;

                productCode = $"{prefix}-{Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper()}";


            } while (await _productRepo.ProductCodeExistsAsync(productCode) && attempts < 10);

            if (attempts >= 10)
                throw new InvalidOperationException("Не вдалося згенерувати унікальний ProductCode");

            return productCode;
        }

        private ProductResponseDto MapToResponseDto(Product product)
        {
            if (product == null) throw new ArgumentNullException(nameof(product));

            return new ProductResponseDto
            {
                Id = product.Id,
                ProductCode = product.ProductCode,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.StockQuantity,
                Category = product.Category,
                SellerId = product.SellerId,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt
            };
        }

        public async Task DeleteProductAsync(Guid productId, Guid sellerId, UserRole userRole)
        {
            var product = await _productRepo.GetProductByIdAsync(productId);

            if (product == null)
                throw new Exception("Product not found");

            if (userRole != UserRole.Admin && product.SellerId != sellerId)
                throw new Exception("You cannot delete this product");

            await _productRepo.DeleteProductAsync(product);
        }

        public async Task<ProductResponseDto?> GetProductByIdAsync(Guid productId)
        {
            var product = await _productRepo.GetProductByIdAsync(productId);

            if (product == null)
            {
                // TODO: replace with NotFoundException
                throw new Exception("Product not found");
            }

            return MapToResponseDto(product);
        }

        public async Task<ProductResponseDto> UpdateProductAsync(Guid productId, UpdateProductDto productDto, Guid userId, UserRole userRole)
        {
            var product = await _productRepo.GetProductByIdAsync(productId);
            if (product == null)
            {
                // TODO: NotFoundException
                throw new Exception("Product not found");
            }

            if (userRole != UserRole.Admin && product.SellerId != userId)
            {
                // TODO: ForbiddenException
                throw new Exception("You cannot update this product");
            }

            product.Name = productDto.Name;
            product.Description = productDto.Description;
            product.Price = productDto.Price;
            product.StockQuantity = productDto.Stock;
            product.Category = productDto.Category;

            await _productRepo.UpdateProductAsync(product);

            return MapToResponseDto(product);
        }

        public async Task<List<ProductResponseDto>> GetSellerProductsAsync(Guid sellerId)
        {
            var products = await _productRepo.GetAllProductsAsync()
                .Where(p => p.SellerId == sellerId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return [.. products.Select(MapToResponseDto)];
        }
        public async Task<List<ProductResponseDto>> GetActiveProductsAsync()
        {
            var products = await _productRepo.GetAllProductsAsync()
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return [.. products.Select(MapToResponseDto)];
        }
    }
}
