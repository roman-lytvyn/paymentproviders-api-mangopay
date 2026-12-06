using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateACardValidationRequest
{
    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("SecureModeReturnURL")]
    public string? SecureModeReturnURL { get; set; }

    [JsonProperty("IpAddress")]
    public string? IpAddress { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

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

    [JsonProperty("ProfilingAttemptReference")]
    public string? ProfilingAttemptReference { get; set; }
}
