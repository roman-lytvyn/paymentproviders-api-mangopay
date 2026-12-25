using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class IndividualRecipientResponse
{
    [JsonProperty("FirstName")]
    public string? FirstName { get; set; }

    [JsonProperty("LastName")]
    public string? LastName { get; set; }

    [JsonProperty("Address")]
    public AddressRecipient? Address { get; set; }
}
