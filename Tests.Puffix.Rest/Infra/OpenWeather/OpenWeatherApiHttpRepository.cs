using Puffix.Rest;

namespace Tests.Puffix.Rest.Infra.OpenWeather;

public class OpenWeatherApiHttpRepository(IHttpClientFactory httpClientFactory) :
    RestHttpRepository<IOpenWeatherApiQueryInformation, IOpenWeatherApiToken>(httpClientFactory),
    IOpenWeatherApiHttpRepository
{
    protected override string? HttpClientName => GetType().AssemblyQualifiedName ?? string.Empty;

    public override IOpenWeatherApiQueryInformation BuildQuery(IOpenWeatherApiToken token, HttpMethod httpMethod, IDictionary<string, IEnumerable<string>> headers, string apiUri, string queryPath, IDictionary<string, string> queryParameters, IQueryContent queryContent)
    {
        return OpenWeatherApiQueryInformation.CreateNewQuery(token, httpMethod, headers, apiUri, queryPath, queryParameters, queryContent);
    }
}