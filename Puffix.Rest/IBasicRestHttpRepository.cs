using Puffix.Rest.Base;

namespace Puffix.Rest;

public interface IBasicRestHttpRepository<BasicQueryInformationContainerT, TokenT> : IBaseRestHttpRepository<BasicQueryInformationContainerT, TokenT, string>
    where BasicQueryInformationContainerT : IQueryInformation<TokenT>
    where TokenT : IToken
{
    BasicQueryInformationContainerT BuildUnauthenticatedQuery(HttpMethod httpMethod, string apiUri, string queryPath, IDictionary<string, string> queryParameters, string queryContent);

    BasicQueryInformationContainerT BuildUnauthenticatedQuery(HttpMethod httpMethod, IDictionary<string, IEnumerable<string>> headers, string apiUri, string queryPath, IDictionary<string, string> queryParameters, string queryContent);

    BasicQueryInformationContainerT BuildAuthenticatedQuery(TokenT token, HttpMethod httpMethod, string apiUri, string queryPath, IDictionary<string, string> queryParameters, string queryContent);

    BasicQueryInformationContainerT BuildAuthenticatedQuery(TokenT token, HttpMethod httpMethod, IDictionary<string, IEnumerable<string>> headers, string apiUri, string queryPath, IDictionary<string, string> queryParameters, string queryContent);
}
