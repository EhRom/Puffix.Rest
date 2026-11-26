using Microsoft.Extensions.Configuration;

namespace Tests.Puffix.Rest.Infra.AzCertificates;

public class AzCertificatesApiToken(IConfiguration configuration) : IAzCertificatesApiToken
{
    private readonly string token = configuration["tokenParamaterName"] ?? string.Empty;

    public IDictionary<string, IEnumerable<string>> GetHeaders()
    {
        return new Dictionary<string, IEnumerable<string>>()
        {
            { IAzCertificatesApiToken.AUTHORIZATION_HEADER_NAME, [$"Beared {token}"] },
        };
    }
}