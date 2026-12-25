using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ClientResponse
{
    [JsonProperty("PlatformType")]
    public string? PlatformType { get; set; }

    [JsonProperty("ClientId")]
    public string? ClientId { get; set; }

    [JsonProperty("Name")]
    public string? Name { get; set; }

    [JsonProperty("RegisteredName")]
    public string? RegisteredName { get; set; }

    [JsonProperty("TechEmails")]
    public List<string>? TechEmails { get; set; }

    [JsonProperty("AdminEmails")]
    public List<string>? AdminEmails { get; set; }

    [JsonProperty("BillingEmails")]
    public List<string>? BillingEmails { get; set; }

    [JsonProperty("FraudEmails")]
    public List<string>? FraudEmails { get; set; }

    [JsonProperty("HeadquartersAddress")]
    public Address? HeadquartersAddress { get; set; }

    [JsonProperty("HeadquartersPhoneNumber")]
    public string? HeadquartersPhoneNumber { get; set; }

    [JsonProperty("TaxNumber")]
    public string? TaxNumber { get; set; }

    [JsonProperty("PlatformCategorization")]
    public ClientResponsePlatformCategorization? PlatformCategorization { get; set; }

    [JsonProperty("PlatformURL")]
    public string? PlatformURL { get; set; }

    [JsonProperty("PlatformDescription")]
    public string? PlatformDescription { get; set; }

    [JsonProperty("CompanyReference")]
    public string? CompanyReference { get; set; }

    [JsonProperty("PrimaryThemeColour")]
    public string? PrimaryThemeColour { get; set; }

    [JsonProperty("PrimaryButtonColour")]
    public string? PrimaryButtonColour { get; set; }

    [JsonProperty("Logo")]
    public string? Logo { get; set; }

    [JsonProperty("CompanyNumber")]
    public string? CompanyNumber { get; set; }

    [JsonProperty("MCC")]
    public string? MCC { get; set; }

    [JsonProperty("Licensor")]
    public string? Licensor { get; set; }
}
