using Puffix.Rest;

namespace Tests.Puffix.Rest.Infra.AzCertificates;

public class AzCertificatesApiHttpRepositoryy(IHttpClientFactory httpClientFactory) :
        RestHttpRepository<IAzCertificatesApiQueryInformation, IAzCertificatesApiToken>(httpClientFactory),
        IAzCertificatesApiHttpRepository
{

    public override IAzCertificatesApiQueryInformation BuildQuery(IAzCertificatesApiToken token, HttpMethod httpMethod, IDictionary<string, IEnumerable<string>> headers, string apiUri, string queryPath, IDictionary<string, string> queryParameters, IQueryContent queryContent)
    {
        return AzCertificatesApiQueryInformation.CreateQuery(token, httpMethod, headers, apiUri, queryPath, queryParameters, queryContent);
    }

}