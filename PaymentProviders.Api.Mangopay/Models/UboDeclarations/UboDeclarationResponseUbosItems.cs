using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class UboDeclarationResponseUbosItems
{
    [JsonProperty("Object (UBO)")]
    public UboDeclarationResponseUbosItemsObjectUbo? ObjectUBO { get; set; }
}
