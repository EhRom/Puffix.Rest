using Puffix.Rest;

namespace Tests.Puffix.Rest.Infra.Ipify;

public class IpifyApiHttpRepository(IHttpClientFactory httpClientFactory) :
    RestHttpRepository<IIpifyApiQueryInformation, IIpifyApiToken>(httpClientFactory),
    IIpifyApiHttpRepository
{
    protected override string? HttpClientName => GetType().AssemblyQualifiedName ?? string.Empty;

    public override IIpifyApiQueryInformation BuildQuery(IIpifyApiToken token, HttpMethod httpMethod, IDictionary<string, IEnumerable<string>> headers, string apiUri, string queryPath, IDictionary<string, string> queryParameters, IQueryContent queryContent)
    {
        return IpifyApiQueryInformation.CreateNewQuery(token, httpMethod, headers, apiUri, queryPath, queryParameters, queryContent);
    }
}