namespace NorthWind.API.Models;

public sealed record ApiResponse(
    bool Success,
    string Message,
    object? Data,
    IReadOnlyDictionary<string, string[]> Errors);
