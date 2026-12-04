using System.Text.Json.Serialization;

namespace Tests.Puffix.Rest.Infra.AzCertificates.AzTokens.Models;

public class AzAccessToken
{
    [JsonPropertyName("token_type")]
    public string TokenType { get; set; } = string.Empty;

    [JsonPropertyName("expires_in")]
    public string ExpiresIn { get; set; } = string.Empty;

    [JsonPropertyName("expires_on")]
    public string ExpiresOn { get; set; } = string.Empty;

    [JsonPropertyName("not_before")]
    public string NotBefore { get; set; } = string.Empty;

    [JsonPropertyName("resource")]
    public string Resource { get; set; } = string.Empty;

    [JsonPropertyName("access_token")]
    public string AccessToken { get; set; } = string.Empty;

    public static bool IsValid(AzAccessToken? accessToken)
    {
        return accessToken is not null &&
               long.TryParse(accessToken.ExpiresOn, out long expiresOn) &&
               long.TryParse(accessToken.NotBefore, out long notBefore) &&
               DateTimeOffset.FromUnixTimeSeconds(expiresOn) > DateTimeOffset.UtcNow &&
               DateTimeOffset.FromUnixTimeSeconds(notBefore) < DateTimeOffset.UtcNow;
    }
}
