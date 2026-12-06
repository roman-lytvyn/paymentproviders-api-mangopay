using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class UboDeclarationResponseUbosItemsObjectUboBirthplace
{
    [JsonProperty("City")]
    public string? City { get; set; }

    [JsonProperty("Country")]
    public string? Country { get; set; }
}
