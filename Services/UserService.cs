using Osp.Models;
using Osp.Models.DTO;
using Osp.Repositories;
using Microsoft.AspNetCore.Identity;

namespace Osp.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepo _userRepo;
        public UserService(IUserRepo userRepo)
        {
            _userRepo = userRepo;
        }
        public async Task<UserResponseDto> CreateUserAsync(CreateUserDto userDto)
        {
            if (await _userRepo.EmailExistsAsync(userDto.Email))
            {
                throw new InvalidOperationException($"Email: {userDto.Email} already exists"); 
            }

            var user = new User
            {
                FirstName = userDto.FirstName,
                LastName = userDto.LastName,
                Email = userDto.Email,
                PhoneNumber = userDto.PhoneNumber,
                CreatedAt = DateTime.UtcNow,
                Role = UserRole.Customer,
                IsActive = true
            };

            var passwordHasher = new PasswordHasher<User>();
            user.PasswordHash = passwordHasher.HashPassword(user, userDto.Password);

            var createdUser =  await _userRepo.AddUserAsync(user);

            return MapToResponseDto(user);
        }

        public async Task<UserResponseDto?> GetUserByIdAsync(Guid id)
        {
            var user = await _userRepo.GetUserByIdAsync(id);

            if (user == null)
            {
                return null;
            }

            return MapToResponseDto(user);
        }

        public UserResponseDto MapToResponseDto(User user)
        {
            return new UserResponseDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Role = user.Role,
                IsActive = user.IsActive
            };
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _userRepo.GetUserByEmailAsync(email);
        }

        public async Task<UserResponseDto> UpdateUserAsync(
                Guid id,
                UpdateUserDto dto,
                Guid currentUserId,
                UserRole currentUserRole)
        {
            var user = await _userRepo.GetUserByIdAsync(id);

            if (user == null)
                throw new ArgumentException($"User {id} not found");

            if (currentUserRole != UserRole.Admin && currentUserId != id)
                throw new UnauthorizedAccessException("Only admin or current user can change the profile");

            if (!string.IsNullOrEmpty(dto.FirstName))
                user.FirstName = dto.FirstName;

            if (!string.IsNullOrEmpty(dto.LastName))
                user.LastName = dto.LastName;

            if (dto.PhoneNumber != null)
                user.PhoneNumber = string.IsNullOrWhiteSpace(dto.PhoneNumber) ? null : dto.PhoneNumber;

            if (dto.IsActive.HasValue)
            {
                if (currentUserRole != UserRole.Admin)
                    throw new UnauthorizedAccessException("Only admins can change user active status");

                user.IsActive = dto.IsActive.Value;
            }

            await _userRepo.UpdateAsync(user);

            user = await _userRepo.GetUserByIdAsync(id);
            return MapToResponseDto(user!);
        }

        public async Task DeleteUserAsync(
                Guid id,
                Guid currentUserId,
                UserRole currentUserRole)
        {
            var user = await _userRepo.GetUserByIdAsync(id);

            if (user == null)
                throw new ArgumentException("User not found");

            if (currentUserRole != UserRole.Admin && currentUserId != id)
                throw new UnauthorizedAccessException("Customer or admin can delete the account");

            if (!user.IsActive)
                return;

            user.IsActive = false;

            await _userRepo.UpdateAsync(user);
        }

    }
}
