using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Osp.Data;
using Osp.Extensions;
using Osp.Models;
using Osp.Models.DTO;
using Osp.Services;
using System.Security.Claims;

namespace Osp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IUserService _userService;

        public UsersController(AppDbContext context, IUserService userService)
        {
            _context = context;
            _userService = userService;
        }
        
        //[Authorize]
        //[HttpPost]
        //public async Task<ActionResult<UserResponseDto>> CreateUser(
        //    [FromBody] CreateUserDto userDto)
        //{
        //    try
        //    {
        //        var crearedUser = await _userService.CreateUserAsync(userDto);

        //        return CreatedAtAction(
        //            nameof(GetUserById),
        //            new { id = crearedUser.Id },
        //            crearedUser);
        //    }
        //    catch (InvalidOperationException ex)
        //    {
        //        return BadRequest(new {message = ex.Message});
        //    }
        //}

        [Authorize]
        [HttpGet("{id}")] 
        public async Task<ActionResult<UserResponseDto>> GetUserById(Guid id)
        {
            var user = await _userService.GetUserByIdAsync(id);

            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserDto dto)
        {
            var currentUserId = User.GetUserId();
            var currentUserRole = User.GetUserRole();

            try
            {
                var user = await _userService.UpdateUserAsync(id, dto, currentUserId, currentUserRole);
                return Ok(user);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        [Authorize]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            var currentUserId = User.GetUserId();
            var role = User.GetUserRole();

            await _userService.DeleteUserAsync(id, currentUserId, role);
            return NoContent();
        }
    }
}
