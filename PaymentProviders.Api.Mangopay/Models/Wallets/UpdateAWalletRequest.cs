using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class UpdateAWalletRequest
{
    [JsonProperty("Description")]
    public string? Description { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }
}
