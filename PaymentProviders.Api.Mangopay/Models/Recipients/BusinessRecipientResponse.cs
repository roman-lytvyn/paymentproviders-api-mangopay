using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class BusinessRecipientResponse
{
    [JsonProperty("BusinessName")]
    public string? BusinessName { get; set; }

    [JsonProperty("Address")]
    public AddressRecipient? Address { get; set; }
}
