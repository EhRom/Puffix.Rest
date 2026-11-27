using Puffix.Rest;

namespace Tests.Puffix.Rest.Infra.AzCertificates;

public interface IAzCertificatesApiHttpRepository : IRestHttpRepository<IAzCertificatesApiQueryInformation, IAzCertificatesApiToken> { }