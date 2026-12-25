using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreatePayoutResponseFallbackReason
{
    [JsonProperty("ResultCode")]
    public string? ResultCode { get; set; }

    [JsonProperty("ResultMessage")]
    public string? ResultMessage { get; set; }
}
