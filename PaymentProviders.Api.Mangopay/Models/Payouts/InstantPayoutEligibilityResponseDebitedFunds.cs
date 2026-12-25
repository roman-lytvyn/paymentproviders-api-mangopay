using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class InstantPayoutEligibilityResponseDebitedFunds
{
    [JsonProperty("IsReachable")]
    public bool? IsReachable { get; set; }

    [JsonProperty("UnreachableReason")]
    public UnreachableReasonInstantPayoutEligibility? UnreachableReason { get; set; }
}
