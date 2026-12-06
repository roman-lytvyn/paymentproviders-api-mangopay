using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class DeactivateAVirtualAccountRequest
{
    [JsonProperty("Active")]
    public bool? Active { get; set; }
}
