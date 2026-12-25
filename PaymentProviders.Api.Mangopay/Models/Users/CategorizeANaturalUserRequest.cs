using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CategorizeANaturalUserRequest
{
    [JsonProperty("UserCategory")]
    public string? UserCategory { get; set; }

    [JsonProperty("TermsAndConditionsAccepted")]
    public bool? TermsAndConditionsAccepted { get; set; }

    [JsonProperty("Email")]
    public string? Email { get; set; }

    [JsonProperty("Birthday")]
    public long? Birthday { get; set; }

    [JsonProperty("Nationality")]
    public string? Nationality { get; set; }

    [JsonProperty("CountryOfResidence")]
    public string? CountryOfResidence { get; set; }

    [JsonProperty("PhoneNumber")]
    public string? PhoneNumber { get; set; }

    [JsonProperty("PhoneNumberCountry")]
    public string? PhoneNumberCountry { get; set; }

    [JsonProperty("ScaContext")]
    public string? ScaContext { get; set; }
}
