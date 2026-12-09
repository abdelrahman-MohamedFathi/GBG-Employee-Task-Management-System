using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace task.Services
{
    public interface INavigationContextService
    {
        /// <summary>
        /// Builds a safe, local URL (Path + QueryString) representing the current request
        /// so child pages can return to it, sanitizing any invalid returnUrl query parameter.
        /// </summary>
        string GetCurrentLocalUrl(HttpRequest request, ClaimsPrincipal user);

        /// <summary>
        /// Returns the safe default landing URL for the authenticated user's active role.
        /// </summary>
        string GetRoleDefaultUrl(ClaimsPrincipal user);

        /// <summary>
        /// Validates a candidate returnUrl against local-URL security checks, loop prevention,
        /// and the authenticated user's role authorization boundaries, returning a safe local URL.
        /// </summary>
        string ResolveReturnUrl(
            ClaimsPrincipal user,
            string? returnUrl,
            string? currentPath = null,
            string? preferredFallback = null);

        /// <summary>
        /// Returns true only when url is a safe local application URL allowed for the user's role
        /// and does not loop back to currentPath or auth/error endpoints.
        /// </summary>
        bool IsValidReturnUrlForUser(ClaimsPrincipal user, string? url, string? currentPath = null);
    }
}
