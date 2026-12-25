using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class PayoutWithModeAppliedResponsePaymentRef
{
    [JsonProperty("ReasonType")]
    public string? ReasonType { get; set; }

    [JsonProperty("ReferenceId")]
    public string? ReferenceId { get; set; }
}
