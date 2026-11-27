using Puffix.Rest;

namespace Tests.Puffix.Rest.Infra.AzCertificates.AzToken;

public class AzTokenApiHttpRepository(IHttpClientFactory httpClientFactory) :
        RestHttpRepository<IAzTokenApiQueryInformation, IAzTokenApiToken>(httpClientFactory),
        IAzTokenApiHttpRepository
{

    public override IAzTokenApiQueryInformation BuildQuery(IAzTokenApiToken token, HttpMethod httpMethod, IDictionary<string, IEnumerable<string>> headers, string apiUri, string queryPath, IDictionary<string, string> queryParameters, IQueryContent queryContent)
    {
        return AzTokenApiQueryInformation.CreateQuery(token, httpMethod, headers, apiUri, queryPath, queryParameters, queryContent);
    }

}