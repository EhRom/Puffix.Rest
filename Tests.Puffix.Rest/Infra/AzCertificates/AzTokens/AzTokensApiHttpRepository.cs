using Puffix.Rest;

namespace Tests.Puffix.Rest.Infra.AzCertificates.AzTokens;

public class AzTokensApiHttpRepository(IHttpClientFactory httpClientFactory) :
        RestHttpRepository<IAzTokensApiQueryInformation, IAzTokensApiToken>(httpClientFactory),
        IAzTokensApiHttpRepository
{
    protected override string? HttpClientName => GetType().AssemblyQualifiedName ?? string.Empty;

    public override IAzTokensApiQueryInformation BuildQuery(IAzTokensApiToken token, HttpMethod httpMethod, IDictionary<string, IEnumerable<string>> headers, string apiUri, string queryPath, IDictionary<string, string> queryParameters, IQueryContent queryContent)
    {
        return AzTokensApiQueryInformation.CreateQuery(token, httpMethod, headers, apiUri, queryPath, queryParameters, queryContent);
    }

}