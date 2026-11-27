using Microsoft.Extensions.Configuration;
using Tests.Puffix.Rest.Infra.AzCertificates.AzTokens;

namespace Tests.Puffix.Rest.Infra.AzCertificates;

public class AzCertificatesApiToken(IConfiguration configuration) : IAzCertificatesApiToken
{
    private readonly string token = configuration["tokenParamaterName"] ?? string.Empty;

    private AzAccessToken? accessToken;

    public void SetToken(AzAccessToken accessToken)
    {
        this.accessToken = accessToken;
    }

    public IDictionary<string, IEnumerable<string>> GetHeaders()
    {
        if (!AzAccessToken.IsValid(accessToken))
            throw new Exception("The token is not valid");

        return new Dictionary<string, IEnumerable<string>>()
        {
            { IAzCertificatesApiToken.AUTHORIZATION_HEADER_NAME, [$"Beared {token}"] },
        };
    }
}