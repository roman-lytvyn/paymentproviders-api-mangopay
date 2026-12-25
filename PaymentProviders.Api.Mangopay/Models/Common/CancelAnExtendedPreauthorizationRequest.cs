using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CancelAnExtendedPreauthorizationRequest
{
    [JsonProperty("PaymentStatus")]
    public string? PaymentStatus { get; set; }
}
