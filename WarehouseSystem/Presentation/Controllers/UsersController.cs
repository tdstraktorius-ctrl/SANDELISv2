using Application.Services.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
using Domain.Constants;

    [ApiController]
    [Route("api/users")]
[Authorize] // General authorization to ensure user is logged in
    public class UsersController : ControllerBase
    {
        private readonly IUsersService _usersService;

        public UsersController(IUsersService usersService)
        {
            _usersService = usersService;
        }

        [HttpGet]
    [Authorize(Policy = Permissions.Users.View)]
        public async Task<IActionResult> GetAll()
        {
            var users = await _usersService.GetAllAsync();
            return Ok(users.Select(u => new { u.Id, u.Username, u.Role, u.Permissions }));
        }

        [HttpGet("{id}")]
    [Authorize(Policy = Permissions.Users.View)]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _usersService.GetByIdAsync(id);
            if (user == null) return NotFound();
            return Ok(new { user.Id, user.Username, user.Role, user.Permissions });
        }

        [HttpPost]
    [Authorize(Policy = Permissions.Users.Create)]
        public async Task<IActionResult> Create([FromBody] CreateUserRequest request)
        {
            var user = new User { Username = request.Username, Role = request.Role };
            var newUser = await _usersService.CreateAsync(user, request.Password);
            return CreatedAtAction(nameof(GetById), new { id = newUser.Id }, newUser);
        }

        [HttpPut("{id}")]
    [Authorize(Policy = Permissions.Users.Edit)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateUserRequest request)
        {
            var user = await _usersService.GetByIdAsync(id);
            if (user == null) return NotFound();

            user.Username = request.Username;
            user.Role = request.Role;
            await _usersService.UpdateAsync(user);
            return NoContent();
        }

        [HttpDelete("{id}")]
    [Authorize(Policy = Permissions.Users.Delete)]
        public async Task<IActionResult> Delete(int id)
        {
            await _usersService.DeleteAsync(id);
            return NoContent();
        }

        [HttpPost("{id}/permissions")]
    [Authorize(Policy = Permissions.Users.ManagePermissions)]
        public async Task<IActionResult> AssignPermission(int id, [FromBody] PermissionRequest request)
        {
            await _usersService.AssignPermissionAsync(id, request.Permission);
            return NoContent();
        }

        [HttpDelete("{id}/permissions")]
    [Authorize(Policy = Permissions.Users.ManagePermissions)]
        public async Task<IActionResult> RevokePermission(int id, [FromBody] PermissionRequest request)
        {
            await _usersService.RevokePermissionAsync(id, request.Permission);
            return NoContent();
        }

        [HttpGet("~/api/permissions")] // Route override to be at the root of api
    [Authorize(Policy = Permissions.Users.ManagePermissions)] // A user who can manage permissions should be able to see them.
        public IActionResult GetAllPermissions()
        {
            var permissions = typeof(Domain.Constants.Permissions)
                .GetNestedTypes()
                .SelectMany(type => type.GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static))
                .Where(field => field.IsLiteral && !field.IsInitOnly)
                .Select(field => (string)field.GetValue(null)!)
                .ToList();

            return Ok(permissions);
        }
    }

    public class CreateUserRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }

    public class UpdateUserRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }

    public class PermissionRequest
    {
        public string Permission { get; set; } = string.Empty;
    }
}
