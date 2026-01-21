namespace Osp.Models.DTO
{
    public record CreateReviewDto(
        Guid ProductId,
        int Rating,
        string? Comment
    );

    public record UpdateReviewDto(
        int Rating,
        string? Comment
    );

    public record ReviewResponseDto(
        Guid Id,
        Guid ProductId,
        Guid CustomerId,
        string CustomerEmail,
        int Rating,
        string? Comment,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );
}
