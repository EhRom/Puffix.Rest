using Puffix.Rest;

namespace Tests.Puffix.Rest.Infra.Ipify;

public class IpifyApiHttpRepository(IHttpClientFactory httpClientFactory) :
    RestHttpRepository<IIpifyApiQueryInformation, IIpifyApiToken>(httpClientFactory),
    IIpifyApiHttpRepository
{
    //public override IIpifyApiQueryInformation BuildAuthenticatedQuery(IIpifyApiToken token, HttpMethod httpMethod, string apiUri, string queryPath, IDictionary<string, string> queryParameters, IQueryContent queryContent)
    //{
    //    IDictionary<string, IEnumerable<string>> headers = new Dictionary<string, IEnumerable<string>>();
    //    return IpifyApiQueryInformation.CreateNewAuthenticatedQuery(token, httpMethod, headers, apiUri, queryPath, queryParameters, queryContent);
    //}

    //public override IIpifyApiQueryInformation BuildAuthenticatedQuery(IIpifyApiToken token, HttpMethod httpMethod, IDictionary<string, IEnumerable<string>> headers, string apiUri, string queryPath, IDictionary<string, string> queryParameters, IQueryContent queryContent)
    //{
    //    return IpifyApiQueryInformation.CreateNewAuthenticatedQuery(token, httpMethod, headers, apiUri, queryPath, queryParameters, queryContent);
    //}

    //public override IIpifyApiQueryInformation BuildUnauthenticatedQuery(HttpMethod httpMethod, string apiUri, string queryPath, IDictionary<string, string> queryParameters, IQueryContent queryContent)
    //{
    //    IDictionary<string, IEnumerable<string>> headers = new Dictionary<string, IEnumerable<string>>();
    //    return IpifyApiQueryInformation.CreateNewUnauthenticatedQuery(httpMethod, headers, apiUri, queryPath, queryParameters, queryContent);
    //}

    //public override IIpifyApiQueryInformation BuildUnauthenticatedQuery(HttpMethod httpMethod, IDictionary<string, IEnumerable<string>> headers, string apiUri, string queryPath, IDictionary<string, string> queryParameters, IQueryContent queryContent)
    //{
    //    return IpifyApiQueryInformation.CreateNewUnauthenticatedQuery(httpMethod, headers, apiUri, queryPath, queryParameters, queryContent);
    //}

    public override IIpifyApiQueryInformation BuildQuery(IIpifyApiToken token, HttpMethod httpMethod, IDictionary<string, IEnumerable<string>> headers, string apiUri, string queryPath, IDictionary<string, string> queryParameters, IQueryContent queryContent)
    {
        return IpifyApiQueryInformation.CreateNewAuthenticatedQuery(token, httpMethod, headers, apiUri, queryPath, queryParameters, queryContent);
    }
}