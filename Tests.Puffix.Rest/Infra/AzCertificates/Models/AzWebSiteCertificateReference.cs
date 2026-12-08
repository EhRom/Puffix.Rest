using System.Text.Json.Serialization;

namespace Tests.Puffix.Rest.Infra.AzCertificates.Models;

public class AzWebSiteCertificateReference
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("location")]
    public string Location { get; set; } = string.Empty;

    [JsonPropertyName("properties")]
    public AzWebSiteCertificateReferenceProperties Properties { get; set; } = new AzWebSiteCertificateReferenceProperties();
}
