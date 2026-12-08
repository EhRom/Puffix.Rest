using Puffix.Rest;

namespace Tests.Puffix.Rest.Infra.AzCertificates.AzTokens;

public class AzTokensApiQueryInformation(HttpMethod httpMethod, IAzTokensApiToken? token, IDictionary<string, IEnumerable<string>> headers, string baseUri, string queryPath, IDictionary<string, string> queryParameters, IQueryContent queryContent) :
    QueryInformation<IAzTokensApiToken>(httpMethod, token, headers, baseUri, queryPath, queryParameters, queryContent),
    IAzTokensApiQueryInformation
{
    public static IAzTokensApiQueryInformation CreateQuery(IAzTokensApiToken token, HttpMethod httpMethod, IDictionary<string, IEnumerable<string>> headers, string apiUri, string queryPath, IDictionary<string, string> queryParameters, IQueryContent queryContent)
    {
        return new AzTokensApiQueryInformation(httpMethod, token, headers, apiUri, queryPath, queryParameters, queryContent);
    }
}