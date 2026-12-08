using System.Text.Json.Serialization;

namespace Tests.Puffix.Rest.Infra.AzCertificates.Models;

public class AzWebSiteCertificateReferenceUpdateQuery
{
    [JsonPropertyName("location")]
    public string Location { get; set; } = string.Empty;


    [JsonPropertyName("properties")]
    public AzWebSiteCertificateReferenceProperties Properties { get; set; } = new AzWebSiteCertificateReferenceProperties();

    public static AzWebSiteCertificateReferenceUpdateQuery CreateNew(AzWebSiteCertificateReference azWebSiteCertificateReference)
    {
        return new AzWebSiteCertificateReferenceUpdateQuery
        {
            Location = azWebSiteCertificateReference.Location,
            Properties = azWebSiteCertificateReference.Properties
        };
    }
}