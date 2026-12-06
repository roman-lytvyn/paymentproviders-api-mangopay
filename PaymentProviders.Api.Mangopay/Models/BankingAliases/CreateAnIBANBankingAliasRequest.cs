using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAnIBANBankingAliasRequest
{
    [JsonProperty("OwnerName")]
    public string? OwnerName { get; set; }

    [JsonProperty("Country")]
    public string? Country { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }
}
