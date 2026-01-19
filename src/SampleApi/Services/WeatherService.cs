using System.Net.Http.Json;
using System.Text.Json;

namespace SampleApi.Services;

public class WeatherService : IWeatherService
{
	private readonly HttpClient _httpClient;
	private readonly string _apiKey;

	public WeatherService(HttpClient httpClient, IConfiguration config)
	{
		_httpClient = httpClient;

		_apiKey = config["OpenWeather:ApiKey"] ?? throw new InvalidOperationException("missing api key");
	}

	public async Task<double> GetCurrentTemperatureCelsiusAsync(string city)
	{
		
		var url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={_apiKey}&units=metric";

		var response = await _httpClient.GetFromJsonAsync<JsonElement>(url);


		if (response.TryGetProperty("main", out var main) &&
			main.TryGetProperty("temp", out var temp))
		{
			return temp.GetDouble();
		}

		throw new Exception("Failed");
	}
}