using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class UserRegulatoryStatusResponseScopeBlocked
{
    [JsonProperty("Inflows")]
    public bool? Inflows { get; set; }

    [JsonProperty("Outflows")]
    public bool? Outflows { get; set; }
}
