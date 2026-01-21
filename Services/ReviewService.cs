using Microsoft.EntityFrameworkCore;
using Osp.Models;
using Osp.Models.DTO;
using Osp.Repositories;

namespace Osp.Services
{

    public class ReviewService : IReviewService
    {
        private readonly IReviewRepo _reviewRepo;
        private readonly IProductRepo _productRepo;
        private readonly IOrderRepo _orderRepo;

        public ReviewService(
            IReviewRepo reviewRepo,
            IProductRepo productRepo,
            IOrderRepo orderRepo)
        {
            _reviewRepo = reviewRepo;
            _productRepo = productRepo;
            _orderRepo = orderRepo;
        }

        public async Task<ReviewResponseDto?> GetReviewByIdAsync(Guid reviewId)
        {
            var review = await _reviewRepo.GetReviewByIdAsync(reviewId);
            return review == null ? null : MapToResponseDto(review);
        }

        public async Task<List<ReviewResponseDto>> GetReviewsByProductIdAsync(Guid productId)
        {
            var reviews = await _reviewRepo.GetReviewsByProductIdAsync(productId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return [.. reviews.Select(MapToResponseDto)];
        }

        public async Task<List<ReviewResponseDto>> GetCustomerReviewsAsync(Guid customerId)
        {
            var reviews = await _reviewRepo.GetReviewsByCustomerIdAsync(customerId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return [.. reviews.Select(MapToResponseDto)];
        }

        public async Task<List<ReviewResponseDto>> GetAllReviewsAsync()
        {
            var reviews = await _reviewRepo.GetAllReviewsAsync()
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return [.. reviews.Select(MapToResponseDto)];
        }

        public async Task<ReviewResponseDto> CreateReviewAsync(CreateReviewDto dto, Guid customerId)
        {
            var product = await _productRepo.GetProductByIdAsync(dto.ProductId);
            if (product == null)
                throw new ArgumentException($"Product {dto.ProductId} not found");

            var existingReview = await _reviewRepo.GetByProductAndCustomerAsync(dto.ProductId, customerId);
            if (existingReview != null)
                throw new InvalidOperationException($"This product {product.Id} was already reviewed by customer {customerId}");

            var hasPurchased = await _orderRepo.GetOrdersByCustomerIdAsync(customerId)
                .AnyAsync(o => o.OrderItems.Any(oi => oi.ProductId == dto.ProductId &&
                                                       o.Status == OrderStatus.Delivered));

            if (!hasPurchased)
                throw new InvalidOperationException("Customer can only review products they have purchased");

            if (dto.Rating < 1 || dto.Rating > 5)
                throw new ArgumentException("Rating must be between 1 and 5");

            var review = new Review
            {
                Id = Guid.NewGuid(),
                ProductId = dto.ProductId,
                CustomerId = customerId,
                Rating = dto.Rating,
                Comment = dto.Comment,
                CreatedAt = DateTime.UtcNow
            };

            await _reviewRepo.CreateReviewAsync(review);

            review = await _reviewRepo.GetReviewByIdAsync(review.Id);
            return MapToResponseDto(review!);
        }

        public async Task<ReviewResponseDto> UpdateReviewAsync(
            Guid reviewId,
            UpdateReviewDto dto,
            Guid customerId)
        {
            var review = await _reviewRepo.GetReviewByIdAsync(reviewId);

            if (review == null)
                throw new ArgumentException($"Review {reviewId} not found");

            if (review.CustomerId != customerId)
                throw new UnauthorizedAccessException("Customer can only edit their own reviews");

            if (dto.Rating < 1 || dto.Rating > 5)
                throw new ArgumentException("Rating must be between 1 and 5");

            review.Rating = dto.Rating;
            review.Comment = dto.Comment;
            review.UpdatedAt = DateTime.UtcNow;

            await _reviewRepo.UpdateReviewAsync(review);

            review = await _reviewRepo.GetReviewByIdAsync(reviewId);
            return MapToResponseDto(review!);
        }

        public async Task DeleteReviewAsync(Guid reviewId, Guid userId, UserRole role)
        {
            var review = await _reviewRepo.GetReviewByIdAsync(reviewId);

            if (review == null)
                throw new ArgumentException($"Review {reviewId} not found");

            if (role == UserRole.Customer && review.CustomerId != userId)
                throw new UnauthorizedAccessException("Customer can only delete their own reviews");

            if (role == UserRole.Seller)
                throw new UnauthorizedAccessException("Sellers cannot delete reviews");

            await _reviewRepo.DeleteReviewAsync(review);
        }

        private static ReviewResponseDto MapToResponseDto(Review review)
        {
            return new ReviewResponseDto(
                review.Id,
                review.ProductId,
                review.CustomerId,
                review.Customer.Email,
                review.Rating,
                review.Comment,
                review.CreatedAt,
                review.UpdatedAt
            );
        }
    }
}
