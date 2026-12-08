using Puffix.Rest.Base;

namespace Puffix.Rest;

public interface IRestHttpRepository<QueryInformationContainerT, TokenT> : IBaseRestHttpRepository<QueryInformationContainerT, TokenT, IQueryContent>
    where QueryInformationContainerT : IQueryInformation<TokenT>
    where TokenT : IToken
{
    QueryInformationContainerT BuildQuery(TokenT token, HttpMethod httpMethod, IDictionary<string, IEnumerable<string>> headers, string apiUri, string queryPath, IDictionary<string, string> queryParameters, IQueryContent queryContent);
}