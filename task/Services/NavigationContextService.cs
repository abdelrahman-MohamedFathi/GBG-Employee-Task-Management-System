using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;

namespace task.Services
{
    public class NavigationContextService : INavigationContextService
    {
        private const int MaxReturnUrlLength = 1500;

        private static readonly HashSet<string> BlockedReturnRoutes = new(StringComparer.OrdinalIgnoreCase)
        {
            "User/Login",
            "User/Register",
            "User/Logout",
            "Home/Error",
            "Home/AccessDenied",
            "Employee/Delete",
            "Department/Delete"
        };

        private static readonly HashSet<string> AdminAllowedRoutes = new(StringComparer.OrdinalIgnoreCase)
        {
            "Home/Index",
            "Home/Privacy",
            "Employee/Index",
            "Employee/Create",
            "Employee/Edit",
            "Employee/ViewDepartment",
            "Employee/Tasks",
            "Employee/EditTask",
            "Manager/Index",
            "Manager/Create",
            "Manager/ViewEmployees",
            "Department/Index",
            "Department/Create",
            "Department/Edit",
            "AssignTask/Index",
            "AssignTask/CreateEmplyeeTask",
            "ActivityLog/Index"
        };

        private static readonly HashSet<string> ManagerAllowedRoutes = new(StringComparer.OrdinalIgnoreCase)
        {
            "Home/Index",
            "Home/Privacy",
            "Manager/MyProfile",
            "Employee/Tasks",
            "Employee/EditTask",
            "AssignTask/CreateEmplyeeTask"
        };

        private static readonly HashSet<string> EmployeeAllowedRoutes = new(StringComparer.OrdinalIgnoreCase)
        {
            "Home/Index",
            "Home/Privacy",
            "Employee/MyProfile",
            "Employee/Tasks",
            "Employee/EditTask"
        };

        private static readonly HashSet<string> PublicAllowedRoutes = new(StringComparer.OrdinalIgnoreCase)
        {
            "Home/Index",
            "Home/Privacy"
        };

        public string GetCurrentLocalUrl(HttpRequest request, ClaimsPrincipal user)
        {
            var basePath = request.PathBase.HasValue ? request.PathBase.Value : string.Empty;
            var path = request.Path.HasValue ? request.Path.Value! : "/";

            if (!request.QueryString.HasValue)
            {
                return $"{basePath}{path}";
            }

            var parsedQuery = QueryHelpers.ParseQuery(request.QueryString.Value);
            var keptPairs = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);

            foreach (var kvp in parsedQuery)
            {
                var value = kvp.Value.ToString();
                if (string.Equals(kvp.Key, "returnUrl", StringComparison.OrdinalIgnoreCase))
                {
                    if (IsValidReturnUrlForUser(user, value, path))
                    {
                        keptPairs[kvp.Key] = value;
                    }
                }
                else
                {
                    keptPairs[kvp.Key] = value;
                }
            }

            var candidate = keptPairs.Count > 0
                ? QueryHelpers.AddQueryString($"{basePath}{path}", keptPairs)
                : $"{basePath}{path}";

            if (candidate.Length > MaxReturnUrlLength)
            {
                return $"{basePath}{path}";
            }

            return candidate;
        }

        public string GetRoleDefaultUrl(ClaimsPrincipal user)
        {
            if (user?.Identity?.IsAuthenticated == true)
            {
                if (user.IsInRole("Admin"))
                    return "/Home/Index";
                if (user.IsInRole("Manager"))
                    return "/Manager/MyProfile";
                if (user.IsInRole("Employee"))
                    return "/Employee/MyProfile";
            }

            return "/Home/Index";
        }

        public string ResolveReturnUrl(
            ClaimsPrincipal user,
            string? returnUrl,
            string? currentPath = null,
            string? preferredFallback = null)
        {
            if (IsValidReturnUrlForUser(user, returnUrl, currentPath))
            {
                return returnUrl!.Trim();
            }

            if (!string.IsNullOrWhiteSpace(preferredFallback) &&
                IsValidReturnUrlForUser(user, preferredFallback, currentPath))
            {
                return preferredFallback.Trim();
            }

            return GetRoleDefaultUrl(user);
        }

        public bool IsValidReturnUrlForUser(ClaimsPrincipal user, string? url, string? currentPath = null)
        {
            if (!IsStrictlyLocalUrl(url, out var pathOnly))
                return false;

            if (!string.IsNullOrWhiteSpace(currentPath))
            {
                var normalizedCurrent = NormalizePathOnly(currentPath);
                if (string.Equals(pathOnly, normalizedCurrent, StringComparison.OrdinalIgnoreCase))
                    return false;
            }

            var routeKey = ExtractControllerActionKey(pathOnly);
            if (routeKey == null || BlockedReturnRoutes.Contains(routeKey))
                return false;

            return IsRouteAllowedForUser(user, routeKey);
        }

        private static bool IsStrictlyLocalUrl(string? url, out string pathOnly)
        {
            pathOnly = string.Empty;
            if (string.IsNullOrWhiteSpace(url))
                return false;

            var trimmed = url.Trim();
            if (trimmed.Length > MaxReturnUrlLength)
                return false;

            // Reject control characters, backslashes, or protocol-relative paths
            if (trimmed.IndexOfAny(new[] { '\r', '\n', '\0', '\t', '\\' }) >= 0)
                return false;

            if (!trimmed.StartsWith("/", StringComparison.Ordinal))
                return false;

            if (trimmed.Length > 1 && (trimmed[1] == '/' || trimmed[1] == '\\'))
                return false;

            // Reject encoded slashes, backslashes, or dot-segment traversal
            if (trimmed.StartsWith("/%2f", StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("/%5c", StringComparison.OrdinalIgnoreCase) ||
                trimmed.Contains("%2e", StringComparison.OrdinalIgnoreCase))
                return false;

            if (!Uri.TryCreate(trimmed, UriKind.Relative, out _))
                return false;

            pathOnly = NormalizePathOnly(trimmed);
            if (string.IsNullOrEmpty(pathOnly) || pathOnly.Contains("..", StringComparison.Ordinal))
                return false;

            var decodedPath = Uri.UnescapeDataString(pathOnly);
            if (decodedPath.Contains("..", StringComparison.Ordinal) ||
                decodedPath.Contains('\\') ||
                decodedPath.Contains("//", StringComparison.Ordinal) ||
                decodedPath.Contains(':') ||
                decodedPath.IndexOfAny(new[] { '\r', '\n', '\0', '\t' }) >= 0)
                return false;

            return true;
        }

        private static string NormalizePathOnly(string url)
        {
            var qIdx = url.IndexOf('?');
            var hIdx = url.IndexOf('#');
            var cutIdx = (qIdx >= 0 && hIdx >= 0) ? Math.Min(qIdx, hIdx)
                       : (qIdx >= 0) ? qIdx
                       : hIdx;

            var path = cutIdx >= 0 ? url[..cutIdx] : url;
            path = path.Trim();
            if (path.Length > 1)
                path = path.TrimEnd('/');

            return string.IsNullOrEmpty(path) ? "/" : path;
        }

        private static string? ExtractControllerActionKey(string pathOnly)
        {
            if (string.Equals(pathOnly, "/", StringComparison.Ordinal))
            {
                // Root "/" maps to User/Login in Program.cs
                return "User/Login";
            }

            var segments = pathOnly.Trim('/').Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (segments.Length == 0)
                return null;

            var controller = segments[0];
            var action = segments.Length >= 2 ? segments[1] : "Index";
            return $"{controller}/{action}";
        }

        private static bool IsRouteAllowedForUser(ClaimsPrincipal user, string routeKey)
        {
            if (user?.Identity?.IsAuthenticated != true)
                return PublicAllowedRoutes.Contains(routeKey);

            if (user.IsInRole("Admin") && AdminAllowedRoutes.Contains(routeKey))
                return true;

            if (user.IsInRole("Manager") && ManagerAllowedRoutes.Contains(routeKey))
                return true;

            if (user.IsInRole("Employee") && EmployeeAllowedRoutes.Contains(routeKey))
                return true;

            return false;
        }
    }
}
