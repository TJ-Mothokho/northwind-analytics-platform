var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var northWindConnectionString = builder.Configuration.GetConnectionString("NorthWindConnection")
    ?? throw new InvalidOperationException("Connection string 'NorthWindConnection' is not configured.");

builder.Services.AddSingleton<NorthWind.Application.Interfaces.IDbConnectionFactory>(
    new NorthWind.Infrastructure.SqlConnectionFactory(northWindConnectionString));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
