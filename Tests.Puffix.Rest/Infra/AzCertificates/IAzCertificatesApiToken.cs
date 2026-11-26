using Puffix.Rest;

namespace Tests.Puffix.Rest.Infra.AzCertificates;

public interface IAzCertificatesApiToken : IHeaderToken
{
    public const string AUTHORIZATION_HEADER_NAME = "Authorization";
}