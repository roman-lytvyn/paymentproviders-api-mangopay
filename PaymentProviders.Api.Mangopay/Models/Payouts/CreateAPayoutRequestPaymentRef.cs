using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAPayoutRequestPaymentRef
{
    [JsonProperty("ReasonType")]
    public string? ReasonType { get; set; }

    [JsonProperty("ReferenceId")]
    public string? ReferenceId { get; set; }
}
