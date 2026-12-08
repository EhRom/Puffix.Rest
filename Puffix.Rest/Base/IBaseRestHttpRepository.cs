namespace Puffix.Rest.Base;

public interface IBaseRestHttpRepository<QueryInformationContainerT, TokenT, QueryContentT>
    where QueryInformationContainerT : IQueryInformation<TokenT>
    where TokenT : IToken
{
    Task<string> HttpAsync(QueryInformationContainerT queryInformation);

    Task<Stream> HttpStreamAsync(QueryInformationContainerT queryInformation);

    Task<ResultT> HttpJsonAsync<ResultT>(QueryInformationContainerT queryInformation);

    Task<IResultInformation<string>> HttpWithStatusAsync(QueryInformationContainerT queryInformation);

    Task<IResultInformation<Stream>> HttpStreamWithStatusAsync(QueryInformationContainerT queryInformation);

    Task<IResultInformation<ResultT>> HttpJsonWithStatusAsync<ResultT>(QueryInformationContainerT queryInformation);
}