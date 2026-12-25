using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ExtendedPreauthorizationResponsePayinsLinked
{
    [JsonProperty("PayinCaptureId")]
    public string? PayinCaptureId { get; set; }

    [JsonProperty("PayinComplementId")]
    public string? PayinComplementId { get; set; }
}
