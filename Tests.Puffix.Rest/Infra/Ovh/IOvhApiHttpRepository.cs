using Puffix.Rest;

namespace Tests.Puffix.Rest.Infra.Ovh;

public interface IOvhApiHttpRepository : IRestHttpRepository<IOvhApiQueryInformation, IOvhApiToken>
{
    IOvhApiQueryInformation BuildQuery(HttpMethod httpMethod, IDictionary<string, IEnumerable<string>> headers, string apiUri, string queryPath, IDictionary<string, string> queryParameters, IQueryContent queryContent);
}