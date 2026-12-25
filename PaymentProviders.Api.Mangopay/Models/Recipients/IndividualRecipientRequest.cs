using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class IndividualRecipientRequest
{
    [JsonProperty("FirstName")]
    public string? FirstName { get; set; }

    [JsonProperty("LastName")]
    public string? LastName { get; set; }

    [JsonProperty("Address")]
    public AddressRecipientRequest? Address { get; set; }
}
