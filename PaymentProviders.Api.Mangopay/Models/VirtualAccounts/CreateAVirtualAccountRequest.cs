using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAVirtualAccountRequest
{
    [JsonProperty("Country")]
    public string? Country { get; set; }

    [JsonProperty("VirtualAccountPurpose")]
    public string? VirtualAccountPurpose { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }
}
