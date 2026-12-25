using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ConsentScope
{
    [JsonProperty("ContactInformationUpdate")]
    public string? ContactInformationUpdate { get; set; }

    [JsonProperty("RecipientRegistration")]
    public string? RecipientRegistration { get; set; }

    [JsonProperty("Transfer")]
    public string? Transfer { get; set; }

    [JsonProperty("ViewAccountInformation")]
    public string? ViewAccountInformation { get; set; }
}
