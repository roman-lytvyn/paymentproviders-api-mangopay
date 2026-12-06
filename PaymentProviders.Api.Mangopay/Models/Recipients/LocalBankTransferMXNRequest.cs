using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class LocalBankTransferMXNRequest
{
    [JsonProperty("Clabe")]
    public string? Clabe { get; set; }

    [JsonProperty("BIC")]
    public string? BIC { get; set; }
}
