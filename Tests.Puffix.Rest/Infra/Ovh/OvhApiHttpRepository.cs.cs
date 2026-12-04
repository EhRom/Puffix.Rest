using Puffix.Rest;

namespace Tests.Puffix.Rest.Infra.Ovh;

public class OvhApiHttpRepository(IHttpClientFactory httpClientFactory) :
    RestHttpRepository<IOvhApiQueryInformation, IOvhApiToken>(httpClientFactory),
    IOvhApiHttpRepository
{
    protected override string? HttpClientName => GetType().AssemblyQualifiedName ?? string.Empty;

    public IOvhApiQueryInformation BuildQuery(HttpMethod httpMethod, IDictionary<string, IEnumerable<string>> headers, string apiUri, string queryPath, IDictionary<string, string> queryParameters, IQueryContent queryContent)
    {
        return OvhApiQueryInformation.CreateNewQuery(default, httpMethod, headers, apiUri, queryPath, queryParameters, queryContent);
    }

    public override IOvhApiQueryInformation BuildQuery(IOvhApiToken token, HttpMethod httpMethod, IDictionary<string, IEnumerable<string>> headers, string apiUri, string queryPath, IDictionary<string, string> queryParameters, IQueryContent queryContent)
    {
        return OvhApiQueryInformation.CreateNewQuery(token, httpMethod, headers, apiUri, queryPath, queryParameters, queryContent);
    }
}