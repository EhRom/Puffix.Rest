using Puffix.Rest;

namespace Tests.Puffix.Rest.Infra.AzCertificates.AzToken;

public class AzTokenApiHttpRepository(IHttpClientFactory httpClientFactory) :
        RestHttpRepository<IAzTokenApiQueryInformation, IAzTokenApiToken>(httpClientFactory),
        IAzTokenApiHttpRepository
{
    public IAzTokenApiQueryInformation BuildAuthenticatedQuery(IAzTokenApiToken token, HttpMethod httpMethod, string apiUri, string queryPath, IDictionary<string, string> queryParameters, IQueryContent queryContent)
    {
        IDictionary<string, IEnumerable<string>> headers = new Dictionary<string, IEnumerable<string>>();
        return AzTokenApiQueryInformation.CreateNewAuthenticatedQuery(token, httpMethod, headers, apiUri, queryPath, queryParameters, queryContent);
    }

    public IAzTokenApiQueryInformation BuildAuthenticatedQuery(IAzTokenApiToken token, HttpMethod httpMethod, IDictionary<string, IEnumerable<string>> headers, string apiUri, string queryPath, IDictionary<string, string> queryParameters, IQueryContent queryContent)
    {
        return AzTokenApiQueryInformation.CreateNewAuthenticatedQuery(token, httpMethod, headers, apiUri, queryPath, queryParameters, queryContent);
    }

    //public override IAzTokenApiQueryInformation BuildUnauthenticatedQuery(HttpMethod httpMethod, string apiUri, string queryPath, IDictionary<string, string> queryParameters, IQueryContent queryContent)
    //{
    //    IDictionary<string, IEnumerable<string>> headers = new Dictionary<string, IEnumerable<string>>();
    //    return AzTokenApiQueryInformation.CreateNewUnauthenticatedQuery(httpMethod, headers, apiUri, queryPath, queryParameters, queryContent);
    //}

    //public override IAzTokenApiQueryInformation BuildUnauthenticatedQuery(HttpMethod httpMethod, IDictionary<string, IEnumerable<string>> headers, string apiUri, string queryPath, IDictionary<string, string> queryParameters, IQueryContent queryContent)
    //{
    //    return AzTokenApiQueryInformation.CreateNewUnauthenticatedQuery(httpMethod, headers, apiUri, queryPath, queryParameters, queryContent);
    //}

    public override IAzTokenApiQueryInformation BuildQuery(IAzTokenApiToken token, HttpMethod httpMethod, IDictionary<string, IEnumerable<string>> headers, string apiUri, string queryPath, IDictionary<string, string> queryParameters, IQueryContent queryContent)
    {
        return AzTokenApiQueryInformation.CreateNewAuthenticatedQuery(token, httpMethod, headers, apiUri, queryPath, queryParameters, queryContent);
    }

}