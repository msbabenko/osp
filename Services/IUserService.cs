using Osp.Models;
using Osp.Models.DTO;

namespace Osp.Services
{
    public interface IUserService
    {
        Task<UserResponseDto> CreateUserAsync(CreateUserDto userDto);
        Task<UserResponseDto?> GetUserByIdAsync(Guid id);


        Task<User?> GetUserByEmailAsync(string email);
        Task<UserResponseDto> UpdateUserAsync(Guid id, UpdateUserDto dto, Guid currentUserId, UserRole currentUserRole);
        Task DeleteUserAsync(Guid id, Guid currentUserId, UserRole currentUserRole);
    }
}
