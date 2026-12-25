using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class UnifiedBankWirePayInResponseReconciliationDetails
{
    [JsonProperty("MatchedFunds")]
    public UnifiedBankWirePayInResponseReconciliationDetailsMatchedFunds? MatchedFunds { get; set; }

    [JsonProperty("ReceivedFunds")]
    public UnifiedBankWirePayInResponseReconciliationDetailsReceivedFunds? ReceivedFunds { get; set; }

    [JsonProperty("ReceivedWireReference")]
    public string? ReceivedWireReference { get; set; }
}
