using SampleApi.Services;
using Microsoft.OpenApi.Models;
using System.Globalization;
using System.Threading;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
builder.Services.AddHttpClient<IWeatherService,WeatherService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("extra", new OpenApiInfo
    {
        Title = "Sample API",
        Version = "extra"
    });
});

var app = builder.Build();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => {  c.SwaggerEndpoint("/swagger/extra/swagger.json", "Sample API extra"); });
}

int brewCallCount = 0;

app.MapGet("/brew-coffee", async (string? city, IWeatherService weather, IDateTimeProvider clock) =>
{
    var now = clock.Now;

    // Default city if none provided
    var cityName = string.IsNullOrWhiteSpace(city) ? "London" : city;

    string message = "Your piping hot coffee is ready";

    try
    {
        double temp = await weather.GetCurrentTemperatureCelsiusAsync(cityName);
        if (temp > 30)
        {
            message = "Your refreshing iced coffee is ready";
        }
    }
    catch
    {
        message = "failed";
    }

    var response = new
    {
        message,
        prepared = now.ToString("yyyy-MM-ddTHH:mm:sszzz")
    };

    return Results.Ok(response);
});

app.Run();


public partial class Program { }