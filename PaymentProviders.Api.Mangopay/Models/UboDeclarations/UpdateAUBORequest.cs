using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class UpdateAUBORequest
{
    [JsonProperty("LastName")]
    public string? LastName { get; set; }

    [JsonProperty("FirstName")]
    public string? FirstName { get; set; }

    [JsonProperty("Birthday")]
    public long? Birthday { get; set; }

    [JsonProperty("Nationality")]
    public string? Nationality { get; set; }

    [JsonProperty("Address")]
    public AddressSubPropsRequired? Address { get; set; }

    [JsonProperty("Birthplace")]
    public UpdateAuboRequestBirthplace? Birthplace { get; set; }

    [JsonProperty("IsActive")]
    public bool? IsActive { get; set; }
}
