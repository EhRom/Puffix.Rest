using Puffix.Rest;

namespace Tests.Puffix.Rest.Infra.OpenWeather;

public interface IOpenWeatherApiQueryInformation : IQueryInformation<IOpenWeatherApiToken>
{
    public static IDictionary<string, IEnumerable<string>> EmptyHeaders = new Dictionary<string, IEnumerable<string>>();

    public static IDictionary<string, string> EmptyQueryParameters = new Dictionary<string, string>();
}