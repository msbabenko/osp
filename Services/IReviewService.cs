using Osp.Models;
using Osp.Models.DTO;

namespace Osp.Services
{
    public interface IReviewService
    {

        Task<ReviewResponseDto> CreateReviewAsync(CreateReviewDto dto, Guid customerId);
        Task<ReviewResponseDto> UpdateReviewAsync(Guid reviewId, UpdateReviewDto dto, Guid customerId);
        Task DeleteReviewAsync(Guid reviewId, Guid userId, UserRole role);

        Task<List<ReviewResponseDto>> GetAllReviewsAsync();
        Task<ReviewResponseDto?> GetReviewByIdAsync(Guid reviewId);
        Task<List<ReviewResponseDto>> GetReviewsByProductIdAsync(Guid productId);
        Task<List<ReviewResponseDto>> GetCustomerReviewsAsync(Guid customerId);
    }
}
