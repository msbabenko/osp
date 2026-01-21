using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;
using Osp.Models;

namespace Osp.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static Guid GetUserId(this ClaimsPrincipal user)
        {
            var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                      ?? user.FindFirst("sub")?.Value;

            if (string.IsNullOrEmpty(userIdClaim))
            {
                throw new InvalidOperationException("User ID claim not found");
            }

            if (!Guid.TryParse(userIdClaim, out var userId))
            {
                throw new InvalidOperationException($"User ID claim '{userIdClaim}' is not a valid GUID");
            }

            return userId;
        }

        public static UserRole GetUserRole(this ClaimsPrincipal user)
        {
            var roleValue = user.FindFirst(ClaimTypes.Role)?.Value;

            if (string.IsNullOrWhiteSpace(roleValue))
                throw new UnauthorizedAccessException("Role claim is missing");

            if (!Enum.TryParse<UserRole>(roleValue, out var role))
                throw new UnauthorizedAccessException($"Invalid role: {roleValue}");

            return role;
        }
    }
}
