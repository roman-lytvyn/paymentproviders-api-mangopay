using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class UnreachableReasonInstantPayoutEligibility
{
    [JsonProperty("Code")]
    public string? Code { get; set; }

    [JsonProperty("Message")]
    public string? Message { get; set; }
}
