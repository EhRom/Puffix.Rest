using Puffix.Rest;

namespace Tests.Puffix.Rest.Infra.AzCertificates;

public interface IAzCertificatesApiQueryInformation : IQueryInformation<IAzCertificatesApiToken>
{
    public static IDictionary<string, IEnumerable<string>> EmptyHeaders = new Dictionary<string, IEnumerable<string>>();

    public static IDictionary<string, string> EmptyQueryParameters = new Dictionary<string, string>();
}
