using Tests.Puffix.Rest.Infra.AzCertificates.AzTokens.Models;

namespace Tests.Puffix.Rest.Infra.AzCertificates;

public class AzCertificatesApiToken : IAzCertificatesApiToken
{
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
            { IAzCertificatesApiToken.AUTHORIZATION_HEADER_NAME, [$"Bearer {accessToken!.AccessToken}"] },
        };
    }
}