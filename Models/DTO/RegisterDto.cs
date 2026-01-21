using System.ComponentModel.DataAnnotations;

namespace Osp.Models.DTO
{
    public class RegisterDto
    {
        [Required, StringLength(50, MinimumLength = 3)]
        public string FirstName { get; set; } = null!;

        [Required, StringLength(50, MinimumLength = 3)]
        public string LastName { get; set; } = null!;

        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; } = null!;

        [Required, StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } = null!;
        [Phone, StringLength(20)]
        public string? PhoneNumber { get; set; }
    }
}
