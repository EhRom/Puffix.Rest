using Puffix.Rest;

namespace Tests.Puffix.Rest.Infra.AzCertificates;

public class AzCertificatesApiQueryInformation(HttpMethod httpMethod, IAzCertificatesApiToken? token, IDictionary<string, IEnumerable<string>> headers, string baseUri, string queryPath, IDictionary<string, string> queryParameters, IQueryContent queryContent) :
    QueryInformation<IAzCertificatesApiToken>(httpMethod, token, headers, baseUri, queryPath, queryParameters, queryContent),
    IAzCertificatesApiQueryInformation
{
    public static IAzCertificatesApiQueryInformation CreateQuery(IAzCertificatesApiToken token, HttpMethod httpMethod, IDictionary<string, IEnumerable<string>> headers, string apiUri, string queryPath, IDictionary<string, string> queryParameters, IQueryContent queryContent)
    {
        return new AzCertificatesApiQueryInformation(httpMethod, token, headers, apiUri, queryPath, queryParameters, queryContent);
    }
}