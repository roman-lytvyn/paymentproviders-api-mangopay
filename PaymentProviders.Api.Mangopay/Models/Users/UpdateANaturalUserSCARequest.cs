using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class UpdateANaturalUserSCARequest
{
    [JsonProperty("FirstName")]
    public string? FirstName { get; set; }

    [JsonProperty("LastName")]
    public string? LastName { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("Email")]
    public string? Email { get; set; }

    [JsonProperty("PhoneNumber")]
    public string? PhoneNumber { get; set; }

    [JsonProperty("PhoneNumberCountry")]
    public string? PhoneNumberCountry { get; set; }

    [JsonProperty("Address")]
    public AddressSubPropsRequired? Address { get; set; }

    [JsonProperty("TermsAndConditionsAccepted")]
    public bool? TermsAndConditionsAccepted { get; set; }

    [JsonProperty("UserCategory")]
    public string? UserCategory { get; set; }

    [JsonProperty("Birthday")]
    public long? Birthday { get; set; }

    [JsonProperty("Nationality")]
    public string? Nationality { get; set; }

    [JsonProperty("CountryOfResidence")]
    public string? CountryOfResidence { get; set; }

    [JsonProperty("Occupation")]
    public string? Occupation { get; set; }

    [JsonProperty("IncomeRange")]
    public long? IncomeRange { get; set; }

    [JsonProperty("ScaContext")]
    public string? ScaContext { get; set; }
}
