using Puffix.Rest;
using Tests.Puffix.Rest.Infra.AzCertificates.AzTokens.Models;

namespace Tests.Puffix.Rest.Infra.AzCertificates;

public interface IAzCertificatesApiToken : IHeaderToken
{
    public const string AUTHORIZATION_HEADER_NAME = "Authorization";

    void SetToken(AzAccessToken accessToken);
}