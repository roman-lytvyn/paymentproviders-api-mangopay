using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class UpdateAClientRequest
{
    [JsonProperty("TechEmails")]
    public List<string>? TechEmails { get; set; }

    [JsonProperty("AdminEmails")]
    public List<string>? AdminEmails { get; set; }

    [JsonProperty("BillingEmails")]
    public List<string>? BillingEmails { get; set; }

    [JsonProperty("FraudEmails")]
    public List<string>? FraudEmails { get; set; }

    [JsonProperty("HeadquartersAddress")]
    public AddressPlatformHeadquarters? HeadquartersAddress { get; set; }

    [JsonProperty("HeadquartersPhoneNumber")]
    public string? HeadquartersPhoneNumber { get; set; }

    [JsonProperty("TaxNumber")]
    public string? TaxNumber { get; set; }

    [JsonProperty("PlatformURL")]
    public string? PlatformURL { get; set; }

    [JsonProperty("PlatformDescription")]
    public string? PlatformDescription { get; set; }

    [JsonProperty("PrimaryThemeColour")]
    public string? PrimaryThemeColour { get; set; }

    [JsonProperty("PrimaryButtonColour")]
    public string? PrimaryButtonColour { get; set; }
}
