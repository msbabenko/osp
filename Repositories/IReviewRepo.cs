using Osp.Models;

namespace Osp.Repositories
{
    public interface IReviewRepo
    {
        Task<Review?> GetReviewByIdAsync(Guid id);
        Task<Review?> GetByProductAndCustomerAsync(Guid productId, Guid customerId);
        IQueryable<Review> GetReviewsByProductIdAsync(Guid productId);
        IQueryable<Review> GetReviewsByCustomerIdAsync(Guid customerId);
        IQueryable<Review> GetAllReviewsAsync();
        Task<Review> CreateReviewAsync(Review review);
        Task UpdateReviewAsync(Review review);
        Task DeleteReviewAsync(Review review);
        Task<bool> ExistsAsync(Guid id);
        Task<bool> CustomerHasReviewedProductAsync(Guid productId, Guid customerId);
    }
}
