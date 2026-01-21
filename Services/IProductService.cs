using Osp.Models;
using Osp.Models.DTO;

namespace Osp.Services
{
    public interface IProductService
    {
        Task<ProductResponseDto> CreateProductAsync(CreateProductDto dto, Guid sellerId);
        
        Task<ProductResponseDto?> GetProductByIdAsync(Guid productId);

        Task<ProductResponseDto> UpdateProductAsync(Guid productId, UpdateProductDto dto,
            Guid userId,
            UserRole role);
        Task DeleteProductAsync(Guid productId, Guid sellerId, UserRole userRole);

        Task<List<ProductResponseDto>> GetSellerProductsAsync(Guid sellerId);
        Task<List<ProductResponseDto>> GetActiveProductsAsync();



    }
}
