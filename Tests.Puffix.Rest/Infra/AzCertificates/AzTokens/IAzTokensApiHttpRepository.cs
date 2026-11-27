using Puffix.Rest;

namespace Tests.Puffix.Rest.Infra.AzCertificates.AzTokens;

public interface IAzTokensApiHttpRepository : IRestHttpRepository<IAzTokensApiQueryInformation, IAzTokensApiToken> { }
