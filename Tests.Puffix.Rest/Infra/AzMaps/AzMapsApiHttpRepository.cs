using Puffix.Rest;

namespace Tests.Puffix.Rest.Infra.AzMaps;

public class AzMapsApiHttpRepository(IHttpClientFactory httpClientFactory) :
    RestHttpRepository<IAzMapsApiQueryInformation, IAzMapsApiToken>(httpClientFactory),
    IAzMapsApiHttpRepository
{
    protected override string? HttpClientName => GetType().AssemblyQualifiedName ?? string.Empty;

    public override IAzMapsApiQueryInformation BuildQuery(IAzMapsApiToken token, HttpMethod httpMethod, IDictionary<string, IEnumerable<string>> headers, string apiUri, string queryPath, IDictionary<string, string> queryParameters, IQueryContent queryContent)
    {
        return AzMapsApiQueryInformation.CreateNewQuery(token, httpMethod, headers, apiUri, queryPath, queryParameters, queryContent);
    }
}