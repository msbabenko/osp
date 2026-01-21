using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Osp.Extensions;
using Osp.Models;
using Osp.Models.DTO;
using Osp.Services;

namespace Osp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewsController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        // Get review by Id - accessible to all users
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetReviewById(Guid id)
        {
            var review = await _reviewService.GetReviewByIdAsync(id);

            if (review == null)
                return NotFound(new { message = "Review not found" });

            return Ok(review);
        }

        // Get all reviews by product Id - accessible to all users
        [HttpGet("product/{productId}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetReviewsByProduct(Guid productId)
        {
            var reviews = await _reviewService.GetReviewsByProductIdAsync(productId);
            return Ok(reviews);
        }

        // Get all reviews by customer Id - only Customer
        [HttpGet("customer")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetCustomerReviews()
        {
            var userId = User.GetUserId();
            var reviews = await _reviewService.GetCustomerReviewsAsync(userId);
            return Ok(reviews);
        }

        // Get all Reviews - only Admin
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllReviews()
        {
            var reviews = await _reviewService.GetAllReviewsAsync();
            return Ok(reviews);
        }

        // Create Review (one customer - one review)
        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> CreateReview([FromBody] CreateReviewDto dto)
        {
            var userId = User.GetUserId();

            var review = await _reviewService.CreateReviewAsync(dto, userId);

            return CreatedAtAction(
                nameof(GetReviewById), 
                new { id = review.Id }, 
                review);
        }

        // Update Review by Id - only Customer
        [HttpPut("{id}")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> UpdateReview(Guid id, [FromBody] UpdateReviewDto dto)
        {
            var userId = User.GetUserId();

            var review = await _reviewService.UpdateReviewAsync(id, dto, userId);
            return Ok(review);
        }

        // Delete Review by Id - Admin or Customer (only own review)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<IActionResult> DeleteReview(Guid id)
        {
            var userId = User.GetUserId();
            var role = User.GetUserRole();

            await _reviewService.DeleteReviewAsync(id, userId, role);
            return NoContent();
        }
    }
}
