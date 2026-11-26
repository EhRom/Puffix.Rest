using Puffix.Rest;

namespace Tests.Puffix.Rest.Infra.AzCertificates.AzToken;

public interface IAzTokenApiHttpRepository : IRestHttpRepository<IAzTokenApiQueryInformation, IAzTokenApiToken> { }
