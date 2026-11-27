using Puffix.Rest;

namespace Tests.Puffix.Rest.Infra.AzCertificates.AzToken;

public class AzTokenApiQueryInformation(HttpMethod httpMethod, IAzTokenApiToken? token, IDictionary<string, IEnumerable<string>> headers, string baseUri, string queryPath, IDictionary<string, string> queryParameters, IQueryContent queryContent) :
    QueryInformation<IAzTokenApiToken>(httpMethod, token, headers, baseUri, queryPath, queryParameters, queryContent),
    IAzTokenApiQueryInformation
{
    public static IAzTokenApiQueryInformation CreateQuery(IAzTokenApiToken token, HttpMethod httpMethod, IDictionary<string, IEnumerable<string>> headers, string apiUri, string queryPath, IDictionary<string, string> queryParameters, IQueryContent queryContent)
    {
        return new AzTokenApiQueryInformation(httpMethod, token, headers, apiUri, queryPath, queryParameters, queryContent);
    }
}