using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using NorthWind.API.Models;
using NorthWind.Application.Exceptions;

namespace NorthWind.API.Middleware;

public sealed class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, message, errors) = exception switch
        {
            NorthWind.Application.Exceptions.ValidationException validation =>
                (StatusCodes.Status400BadRequest, validation.Message, validation.Errors),
            FluentValidation.ValidationException validation =>
                (StatusCodes.Status400BadRequest,
                    "One or more validation errors occurred.",
                    validation.Errors
                        .GroupBy(error => error.PropertyName)
                        .ToDictionary(
                            group => group.Key,
                            group => group.Select(error => error.ErrorMessage).Distinct().ToArray())),
            InvalidRequestException invalidRequest =>
                (StatusCodes.Status400BadRequest, invalidRequest.Message, EmptyErrors),
            ArgumentException =>
                (StatusCodes.Status400BadRequest, "The request is invalid.", EmptyErrors),
            BadHttpRequestException =>
                (StatusCodes.Status400BadRequest, "The request is invalid.", EmptyErrors),
            NotFoundException notFound =>
                (StatusCodes.Status404NotFound, notFound.Message, EmptyErrors),
            ForbiddenException forbidden =>
                (StatusCodes.Status403Forbidden, forbidden.Message, EmptyErrors),
            ConflictException conflict =>
                (StatusCodes.Status409Conflict, conflict.Message, EmptyErrors),
            NorthWind.Application.Exceptions.InvalidOperationException invalidOperation =>
                (StatusCodes.Status400BadRequest, invalidOperation.Message, EmptyErrors),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.", EmptyErrors)
        };

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception while processing request");
        }
        else
        {
            logger.LogWarning(
                "Request failed with status code {StatusCode}: {FailureMessage}",
                statusCode,
                message);
        }

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(
            new ApiResponse(false, message, null, errors),
            cancellationToken);
        return true;
    }

    private static IReadOnlyDictionary<string, string[]> EmptyErrors { get; } =
        new Dictionary<string, string[]>();
}
