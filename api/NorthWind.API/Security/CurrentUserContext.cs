using NorthWind.Application.Authorization;
using NorthWind.Application.Exceptions;

namespace NorthWind.API.Security;

public sealed class CurrentUserContext : ICurrentUserContext
{
    private readonly NorthwindRole _role;
    private readonly int? _employeeId;

    public CurrentUserContext(IHttpContextAccessor httpContextAccessor)
    {
        var headers = httpContextAccessor.HttpContext?.Request.Headers;
        if (headers is null || !headers.TryGetValue("X-Northwind-Role", out var roleValue))
            throw new InvalidRequestException("X-Northwind-Role header is required.");

        if (!TryParseRole(roleValue.ToString(), out _role))
            throw new InvalidRequestException("X-Northwind-Role contains an unsupported role.");

        if (headers.TryGetValue("X-Northwind-Employee-Id", out var employeeValue))
        {
            if (!int.TryParse(employeeValue.ToString(), out var employeeId) || employeeId <= 0)
                throw new InvalidRequestException("X-Northwind-Employee-Id must be a positive integer.");
            _employeeId = employeeId;
        }
    }

    public NorthwindRole Role => _role;
    public int? EmployeeId => _employeeId;

    private static bool TryParseRole(string value, out NorthwindRole role)
    {
        return Enum.TryParse(value, ignoreCase: false, out role)
            && Enum.IsDefined(role);
    }
}
