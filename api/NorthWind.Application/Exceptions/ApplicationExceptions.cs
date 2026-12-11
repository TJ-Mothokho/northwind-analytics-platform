namespace NorthWind.Application.Exceptions;

public abstract class ApplicationExceptionBase : Exception
{
    protected ApplicationExceptionBase(string message) : base(message) { }
}

public sealed class NotFoundException : ApplicationExceptionBase
{
    public NotFoundException(string message) : base(message) { }
}

public sealed class ForbiddenException : ApplicationExceptionBase
{
    public ForbiddenException(string message) : base(message) { }
}

public sealed class InvalidRequestException : ApplicationExceptionBase
{
    public InvalidRequestException(string message) : base(message) { }
}

public sealed class ConflictException : ApplicationExceptionBase
{
    public ConflictException(string message) : base(message) { }
}

public sealed class ValidationException : ApplicationExceptionBase
{
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public ValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base("One or more validation errors occurred.")
    {
        Errors = errors;
    }
}

public sealed class InvalidOperationException : ApplicationExceptionBase
{
    public InvalidOperationException(string message) : base(message) { }
}
