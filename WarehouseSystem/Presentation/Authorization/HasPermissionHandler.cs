using Infrastructure.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Presentation.Authorization
{
    public class HasPermissionHandler : AuthorizationHandler<HasPermissionRequirement>
    {
        private readonly IUsersRepository _usersRepository;

        public HasPermissionHandler(IUsersRepository usersRepository)
        {
            _usersRepository = usersRepository;
        }

        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, HasPermissionRequirement requirement)
        {
            var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
            {
                return; // No user ID claim, so fail.
            }

            var user = await _usersRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return; // User not found in our system.
            }

            // Check if the user has the specific permission. This applies to all users, including Admin.
            // The Admin's power comes from being seeded with all permissions.
            if (!string.IsNullOrWhiteSpace(user.Permissions))
            {
                var userPermissions = user.Permissions.Split(',').Select(p => p.Trim()).ToList();
                if (userPermissions.Contains(requirement.Permission))
                {
                    context.Succeed(requirement);
                    return;
                }
            }
        }
    }
}
