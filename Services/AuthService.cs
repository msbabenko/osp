using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Osp.Data;
using Osp.Models;
using Osp.Models.DTO;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Osp.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;
        private readonly IUserService _userService;

        public AuthService(AppDbContext context, IConfiguration config, IUserService userService)
        {
            _context = context;
            _config = config;
            _userService = userService;

           
        }
        public async Task<string> LoginAsync(LoginDto dto)
        {
            var user = await _userService.GetUserByEmailAsync(dto.Email);
            if (user == null)
                throw new InvalidOperationException("Invalid email or password");

            var passwordHasher = new PasswordHasher<User>();
            var verificationResult = passwordHasher.VerifyHashedPassword(
                new User { Id = user.Id, PasswordHash = user.PasswordHash! },
                user.PasswordHash!,
                dto.Password
            );

            if (verificationResult == PasswordVerificationResult.Failed)
                throw new InvalidOperationException("Invalid email or password");

            var userDto = MapToResponseDto(user);

            return GenerateJwt(userDto);
        }

        private UserResponseDto MapToResponseDto(User user)
        {
            return new UserResponseDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Role = user.Role
            };
        }
        public async Task<string> RegisterAsync(RegisterDto dto)
        {
            var createDto = new CreateUserDto
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Password = dto.Password
            };

            var userResponse = await _userService.CreateUserAsync(createDto);

            return GenerateJwt(userResponse);
        }

        private string GenerateJwt(UserResponseDto user)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(12),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }


    }
}
