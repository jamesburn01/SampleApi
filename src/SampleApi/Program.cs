using SampleApi.Services;
using Microsoft.OpenApi.Models;
using System.Globalization;
using System.Threading;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Sample API ☕",
        Version = "v1"
    });
});

var app = builder.Build();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

int brewCallCount = 0;

app.MapGet("/brew-coffee", (IDateTimeProvider clock) =>
{
    var now = clock.Now;

    if (now.Month == 4 && now.Day == 1)
        return Results.StatusCode(418);

    var callNumber = Interlocked.Increment(ref brewCallCount);

    if (callNumber % 5 == 0)
        return Results.StatusCode(503);

    return Results.Ok(new
    {
        message = "Your piping hot coffee is ready",
        prepared = now.ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture)
    });
});

app.Run();


public partial class Program { }