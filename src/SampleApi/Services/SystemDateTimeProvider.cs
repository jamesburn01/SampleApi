namespace SampleApi.Services;

public class SystemDateTimeProvider : IDateTimeProvider
{
	public DateTime Now => DateTime.Now;
}