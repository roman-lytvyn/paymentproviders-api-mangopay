using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class LegalRepresentativeResponse
{
    [JsonProperty("FirstName")]
    public string? FirstName { get; set; }

    [JsonProperty("LastName")]
    public string? LastName { get; set; }

    [JsonProperty("ProofOfIdentity")]
    public string? ProofOfIdentity { get; set; }

    [JsonProperty("Birthday")]
    public long? Birthday { get; set; }

    [JsonProperty("Nationality")]
    public string? Nationality { get; set; }

    [JsonProperty("CountryOfResidence")]
    public string? CountryOfResidence { get; set; }

    [JsonProperty("Email")]
    public string? Email { get; set; }

    [JsonProperty("PhoneNumberCountry")]
    public string? PhoneNumberCountry { get; set; }

    [JsonProperty("PhoneNumber")]
    public string? PhoneNumber { get; set; }
}
