using System.Text.Json.Serialization;

namespace Tests.Puffix.Rest.Infra.AzCertificates.Models;

public class AzWebSiteCertificateReferenceProperties
{
    [JsonPropertyName("thumbprint")]
    public string Thumbprint { get; set; } = string.Empty;

    [JsonPropertyName("keyVaultId")]
    public string KeyVaultId { get; set; } = string.Empty;

    [JsonPropertyName("keyVaultSecretName")]
    public string KeyVaultSecretName { get; set; } = string.Empty;

    [JsonPropertyName("keyVaultSecretStatus")]
    public string KeyVaultSecretStatus { get; set; } = string.Empty;

    [JsonPropertyName("webSpace")]
    public string WebSpace { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("resourceGroup")]
    public string ResourceGroup { get; set; } = string.Empty;
}
