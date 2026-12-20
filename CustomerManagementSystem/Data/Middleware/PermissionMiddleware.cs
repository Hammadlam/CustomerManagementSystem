using CustomerManagementSystemAPI.Data.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

public class PermissionMiddleware
{
    private readonly RequestDelegate _next;

    public PermissionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        IPermissionService permissionService)
    {
        // Only API requests
        if (!context.Request.Path
            .StartsWithSegments("/api"))
        {
            await _next(context);
            return;
        }

        // Login / AllowAnonymous endpoints
        var endpoint = context.GetEndpoint();

        if (endpoint?.Metadata
            .GetMetadata<IAllowAnonymous>() != null)
        {
            await _next(context);
            return;
        }

        // Authentication
        if (context.User?.Identity?.IsAuthenticated != true)
        {
            context.Response.StatusCode =
                StatusCodes.Status401Unauthorized;

            return;
        }

        // SuperAdmin bypass
        if (context.User.IsInRole("SuperAdmin"))
        {
            await _next(context);
            return;
        }

        // Get UserId from JWT
        var userId = GetUserId(context.User);

        if (!userId.HasValue)
        {
            context.Response.StatusCode =
                StatusCodes.Status401Unauthorized;

            return;
        }

        //var requestPath = context.Request.Path.Value;

        //if (string.IsNullOrWhiteSpace(requestPath))
        //{
        //    context.Response.StatusCode =
        //        StatusCodes.Status403Forbidden;

        //    return;
        //}
        // Get actual endpoint route
        if (endpoint is not RouteEndpoint routeEndpoint)
        {
            context.Response.StatusCode =
                StatusCodes.Status403Forbidden;

            return;
        }

        var apiRoute =
            routeEndpoint.RoutePattern.RawText;

        if (string.IsNullOrWhiteSpace(apiRoute))
        {
            context.Response.StatusCode =
                StatusCodes.Status403Forbidden;

            return;
        }

        // Convert:
        // api/employee/list
        // →
        // /employee/list

        var permissionRoute =
            ConvertApiRouteToPermissionRoute(apiRoute);

        var allowed =
            await permissionService
                .HasPermissionAsync(
                    userId.Value,
                    permissionRoute);

        if (!allowed)
        {
            context.Response.StatusCode =
                StatusCodes.Status403Forbidden;

            await context.Response.WriteAsJsonAsync(
                new
                {
                    success = false,
                    message =
                        "You do not have permission to access this resource."
                });

            return;
        }

        await _next(context);
    }

    private static int? GetUserId(
        ClaimsPrincipal user)
    {
        var value =
            user.FindFirst("UserId")?.Value
            ?? user.FindFirst(
                ClaimTypes.NameIdentifier)?.Value
            ?? user.FindFirst("userId")?.Value
            ?? user.FindFirst("sub")?.Value;

        if (int.TryParse(value, out int userId))
            return userId;

        return null;
    }

    private static string ConvertApiRouteToPermissionRoute(
        string apiRoute)
    {
        apiRoute = NormalizeRoute(apiRoute);

        if (apiRoute.StartsWith(
                "api/",
                StringComparison.OrdinalIgnoreCase))
        {
            apiRoute = apiRoute.Substring(4);
        }

        return NormalizeRoute("/" + apiRoute);
    }

    private static string NormalizeRoute(
        string route)
    {
        route = route.Trim();

        route = route.Split('?')[0];

        route = route.TrimStart('/');

        route = route.TrimEnd('/');

        return "/" + route;
    }
}