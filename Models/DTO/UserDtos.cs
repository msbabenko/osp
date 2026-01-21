using System.ComponentModel.DataAnnotations;

namespace Osp.Models.DTO
{
    public class CreateUserDto
    {
        [Required, StringLength(50, MinimumLength = 3)]
        public string FirstName { get; set; } = String.Empty;

        [Required, StringLength(50, MinimumLength = 3)]
        public string LastName { get; set; } = String.Empty;

        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; } = String.Empty;

        [Required, StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } = String.Empty;
        [Phone, StringLength(20)]
        public string? PhoneNumber { get; set; }
    }

    public record UpdateUserDto
    {
        [StringLength(50, MinimumLength = 3)]
        public string? FirstName { get; set; }

        [StringLength(50, MinimumLength = 3)]
        public string? LastName { get; set; }


        [Phone, StringLength(20)]
        public string? PhoneNumber { get; set; }

        public bool? IsActive { get; set; }
    }

    public class UserResponseDto
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = String.Empty;
        public string LastName { get; set; } = String.Empty;
        public string Email { get; set; } = String.Empty;
        public string? PhoneNumber { get; set; }
        public UserRole Role { get; set; }
        public bool IsActive { get; set; }
    }
}
