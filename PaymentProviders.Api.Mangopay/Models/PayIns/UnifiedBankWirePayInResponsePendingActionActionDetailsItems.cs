using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class UnifiedBankWirePayInResponsePendingActionActionDetailsItems
{
    [JsonProperty("UserId")]
    public string? UserId { get; set; }
}
