using NorthWind.Application;
using NorthWind.Infrastructure;
using NorthWind.Application.Authorization;
using NorthWind.API.Security;
using NorthWind.API.Middleware;
using NorthWind.API.Models;
using Serilog;
using Serilog.Events;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog((context, services, configuration) =>
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext());

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserContext, CurrentUserContext>();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseMiddleware<RequestLogContextMiddleware>();
app.UseSerilogRequestLogging(options =>
{
    options.GetLevel = (_, _, _) => LogEventLevel.Information;
    options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
    {
        diagnosticContext.Set("TraceId", System.Diagnostics.Activity.Current?.TraceId.ToString() ?? httpContext.TraceIdentifier);
        diagnosticContext.Set("RequestId", httpContext.TraceIdentifier);
    };
});

app.UseExceptionHandler();
app.UseStatusCodePages(statusCodeContext =>
{
    var context = statusCodeContext.HttpContext;
    var response = context.Response;
    if (response.HasStarted)
        return Task.CompletedTask;

    var message = response.StatusCode switch
    {
        StatusCodes.Status400BadRequest => "The request is invalid.",
        StatusCodes.Status403Forbidden => "The requested operation is forbidden.",
        StatusCodes.Status404NotFound => "The requested resource was not found.",
        StatusCodes.Status409Conflict => "The request conflicts with the current resource state.",
        _ when response.StatusCode >= StatusCodes.Status500InternalServerError => "An unexpected error occurred.",
        _ => "The request could not be completed."
    };

    return response.WriteAsJsonAsync(
        new ApiResponse(false, message, null, new Dictionary<string, string[]>()),
        context.RequestAborted);
});

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

try
{
    app.Run();
}
finally
{
    Log.CloseAndFlush();
}
