using Microsoft.AspNetCore.Authorization;

namespace Presentation.Authorization
{
    public class HasPermissionRequirement : IAuthorizationRequirement
    {
        public string Permission { get; }

        public HasPermissionRequirement(string permission)
        {
            Permission = permission;
        }
    }
}
