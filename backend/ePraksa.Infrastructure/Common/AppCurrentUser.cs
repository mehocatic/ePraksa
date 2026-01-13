using System.Security.Claims;
using ePraksa.Application.Abstractions;
using Microsoft.AspNetCore.Http;

namespace ePraksa.Infrastructure.Common;

public sealed class AppCurrentUser : IAppCurrentUser
{
    private readonly IHttpContextAccessor _http;

    public AppCurrentUser(IHttpContextAccessor http)
        => _http = http;

    private ClaimsPrincipal? User => _http.HttpContext?.User;

    public int? UserId =>
        int.TryParse(User?.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    public string? Email =>
        User?.FindFirstValue(ClaimTypes.Email);

    public bool IsAuthenticated =>
        User?.Identity?.IsAuthenticated == true;

    public bool IsAdmin =>
        User?.FindFirstValue("is_admin")?.Equals("true", StringComparison.OrdinalIgnoreCase) ?? false;

    public bool IsManager =>
        User?.FindFirstValue("is_manager")?.Equals("true", StringComparison.OrdinalIgnoreCase) ?? false;

    public bool IsEmployee =>
        User?.FindFirstValue("is_employee")?.Equals("true", StringComparison.OrdinalIgnoreCase) ?? false;

    public bool IsCompany =>
        User?.FindFirstValue("is_company")?.Equals("true", StringComparison.OrdinalIgnoreCase) ?? false;
}
