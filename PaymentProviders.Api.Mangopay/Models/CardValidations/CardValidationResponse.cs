using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CardValidationResponse
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("SecureModeReturnURL")]
    public string? SecureModeReturnURL { get; set; }

    [JsonProperty("SecureModeRedirectURL")]
    public string? SecureModeRedirectURL { get; set; }

    [JsonProperty("SecureModeNeeded")]
    public bool? SecureModeNeeded { get; set; }

    [JsonProperty("IpAddress")]
    public string? IpAddress { get; set; }

    [JsonProperty("BrowserInfo")]
    public BrowserInfo? BrowserInfo { get; set; }

    [JsonProperty("PreferredCardNetwork")]
    public string? PreferredCardNetwork { get; set; }

    [JsonProperty("PaymentCategory")]
    public string? PaymentCategory { get; set; }

    [JsonProperty("SecureMode")]
    public string? SecureMode { get; set; }

    [JsonProperty("ValidationUsage")]
    public string? ValidationUsage { get; set; }

    [JsonProperty("Validity")]
    public string? Validity { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("Type")]
    public string? Type { get; set; }

    [JsonProperty("Applied3DSVersion")]
    public string? Applied3DSVersion { get; set; }

    [JsonProperty("ResultCode")]
    public string? ResultCode { get; set; }

    [JsonProperty("ResultMessage")]
    public string? ResultMessage { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("CardInfo")]
    public CardInfo? CardInfo { get; set; }

    [JsonProperty("AuthenticationResult")]
    public AuthenticationResult? AuthenticationResult { get; set; }
}
