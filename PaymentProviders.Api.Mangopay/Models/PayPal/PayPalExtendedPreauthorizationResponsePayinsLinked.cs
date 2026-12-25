using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class PayPalExtendedPreauthorizationResponsePayinsLinked
{
    [JsonProperty("PayinCaptureId")]
    public string? PayinCaptureId { get; set; }

    [JsonProperty("PayinComplementId")]
    public string? PayinComplementId { get; set; }
}
