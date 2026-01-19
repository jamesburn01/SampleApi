namespace SampleApi.Services;

public interface IWeatherService
{
	Task<double> GetCurrentTemperatureCelsiusAsync(string city);
}