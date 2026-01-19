namespace SampleApi.Services;

public interface IDateTimeProvider
{
	DateTime Now { get; }
}