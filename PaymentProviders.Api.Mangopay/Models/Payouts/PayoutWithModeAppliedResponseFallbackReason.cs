using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class PayoutWithModeAppliedResponseFallbackReason
{
    [JsonProperty("ResultCode")]
    public string? ResultCode { get; set; }

    [JsonProperty("ResultMessage")]
    public string? ResultMessage { get; set; }
}
