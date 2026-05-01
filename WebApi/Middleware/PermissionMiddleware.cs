using Domain.Interfaces;
using System.Security.Claims;

namespace WebApi.Middleware;
public class PermissionMiddleware
{
	private readonly RequestDelegate _next;
	private static readonly HashSet<string> OpenEndpoints = new()
	{
		"/api/auth/login",
		"/api/auth/register",
		"/api/auth/forgot-password"
	};

	public PermissionMiddleware(RequestDelegate next) => _next = next;

	public async Task Invoke(HttpContext context, IUnitOfWork unitOfWork)
	{
		var user = context.User;

		var path = context.Request.Path.Value;

		// ✅ Skip permission check if the endpoint is open
		if (OpenEndpoints.Contains(path))
		{
			await _next(context);
			return;
		}
		if (!user.Identity?.IsAuthenticated ?? true)
		{
			context.Response.StatusCode = 401;
			await context.Response.WriteAsync("Unauthorized");
			return;
		}

		var roleName = user.FindFirst(ClaimTypes.Role)?.Value;
		//var permissionClaim = user.FindFirst("Permission")?.Value;
		var permissionClaims = user.FindAll("Permission").Select(c => c.Value).ToList();


		var role = await unitOfWork.Roles.FirstOrDefaultAsync(x=> x.Name == roleName);
		if (role == null)
		{
			context.Response.StatusCode = 403;
			await context.Response.WriteAsync("Forbidden: Role not found");
			return;
		}
		// ✅ Check if user has any permission claims
		if (permissionClaims.Count == 0)
		{
			context.Response.StatusCode = 403;
			await context.Response.WriteAsync("Forbidden: No permission claims");
			return;
		}

		// ✅ Check if user has any matching permission
		bool hasPermission = await unitOfWork.RolePermissions
			.UserHasPermission(roleName, path, permissionClaims); // Pass the list instead


		if (!hasPermission)
		{
			context.Response.StatusCode = 403;
			await context.Response.WriteAsync("Forbidden: No Permission");
			return;
		}

		await _next(context);
	}
}