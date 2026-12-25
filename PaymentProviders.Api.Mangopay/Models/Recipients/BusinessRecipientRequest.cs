using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class BusinessRecipientRequest
{
    [JsonProperty("BusinessName")]
    public string? BusinessName { get; set; }

    [JsonProperty("Address")]
    public AddressRecipientRequest? Address { get; set; }
}
