namespace NorthWind.Application.Authorization;

public interface ICurrentUserContext
{
    NorthwindRole Role { get; }
    int? EmployeeId { get; }
}
