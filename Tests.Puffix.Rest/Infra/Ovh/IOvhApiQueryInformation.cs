using Puffix.Rest;

namespace Tests.Puffix.Rest.Infra.Ovh;

public interface IOvhApiQueryInformation : IQueryInformation<IOvhApiToken>
{
    public static IDictionary<string, IEnumerable<string>> EmptyHeaders = new Dictionary<string, IEnumerable<string>>();

    public static IDictionary<string, string> EmptyQueryParameters = new Dictionary<string, string>();
}