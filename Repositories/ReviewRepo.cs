using Osp.Models;
using Osp.Data;
using Microsoft.EntityFrameworkCore;

namespace Osp.Repositories
{
    public class ReviewRepo : IReviewRepo
    {
        private readonly AppDbContext _context;

        public ReviewRepo(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Review?> GetReviewByIdAsync(Guid id)
        {
            return await _context.Reviews
                .Include(r => r.Product)
                .Include(r => r.Customer)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<Review?> GetByProductAndCustomerAsync(Guid productId, Guid customerId)
        {
            return await _context.Reviews
                .Include(r => r.Product)
                .Include(r => r.Customer)
                .FirstOrDefaultAsync(r => r.ProductId == productId && r.CustomerId == customerId);
        }

        public IQueryable<Review> GetReviewsByProductIdAsync(Guid productId)
        {
            return _context.Reviews
                .AsNoTracking()
                .Include(r => r.Customer)
                .Where(r => r.ProductId == productId);
        }

        public IQueryable<Review> GetReviewsByCustomerIdAsync(Guid customerId)
        {
            return _context.Reviews
                .AsNoTracking()
                .Include(r => r.Product)
                .Where(r => r.CustomerId == customerId);
        }

        public IQueryable<Review> GetAllReviewsAsync()
        {
            return _context.Reviews
                .AsNoTracking()
                .Include(r => r.Product)
                .Include(r => r.Customer);
        }

        public async Task<Review> CreateReviewAsync(Review review)
        {
            await _context.Reviews.AddAsync(review);
            await _context.SaveChangesAsync();
            return review;
        }

        public async Task UpdateReviewAsync(Review review)
        {
            _context.Reviews.Update(review);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteReviewAsync(Review review)
        {
            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _context.Reviews.AnyAsync(r => r.Id == id);
        }

        public async Task<bool> CustomerHasReviewedProductAsync(Guid productId, Guid customerId)
        {
            return await _context.Reviews
                .AnyAsync(r => r.ProductId == productId && r.CustomerId == customerId);
        }
    }
}
