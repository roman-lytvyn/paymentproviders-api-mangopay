using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class LegalRepresentativeCategorizeRequest
{
    [JsonProperty("Birthday")]
    public long? Birthday { get; set; }

    [JsonProperty("Nationality")]
    public string? Nationality { get; set; }

    [JsonProperty("CountryOfResidence")]
    public string? CountryOfResidence { get; set; }

    [JsonProperty("Email")]
    public string? Email { get; set; }

    [JsonProperty("PhoneNumber")]
    public string? PhoneNumber { get; set; }

    [JsonProperty("PhoneNumberCountry")]
    public string? PhoneNumberCountry { get; set; }
}
