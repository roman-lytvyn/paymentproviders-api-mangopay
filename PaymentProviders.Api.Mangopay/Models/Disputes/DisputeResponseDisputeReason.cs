using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class DisputeResponseDisputeReason
{
    [JsonProperty("DisputeReasonType")]
    public string? DisputeReasonType { get; set; }

    [JsonProperty("DisputeReasonMessage")]
    public string? DisputeReasonMessage { get; set; }
}
