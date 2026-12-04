using System.Text.Json.Serialization;

namespace Tests.Puffix.Rest.Infra.AzCertificates.Models;

public class AzWebSiteCertificateReferenceCollection
{
    [JsonPropertyName("value")]
    public IEnumerable<AzWebSiteCertificateReference> Collection { get; set; } = [];
}
