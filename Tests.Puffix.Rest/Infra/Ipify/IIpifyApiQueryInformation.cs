using Puffix.Rest;

namespace Tests.Puffix.Rest.Infra.Ipify;

public interface IIpifyApiQueryInformation : IQueryInformation<IIpifyApiToken>
{
    public static IDictionary<string, IEnumerable<string>> EmptyHeaders = new Dictionary<string, IEnumerable<string>>();

    public static IDictionary<string, string> EmptyQueryParameters = new Dictionary<string, string>();
}