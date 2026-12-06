using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class UnifiedBankWirePayInResponsePendingAction
{
    [JsonProperty("Action")]
    public string? Action { get; set; }

    [JsonProperty("ActionDetails")]
    public List<UnifiedBankWirePayInResponsePendingActionActionDetailsItems>? ActionDetails { get; set; }

    [JsonProperty("ExpiryDate")]
    public long? ExpiryDate { get; set; }
}
