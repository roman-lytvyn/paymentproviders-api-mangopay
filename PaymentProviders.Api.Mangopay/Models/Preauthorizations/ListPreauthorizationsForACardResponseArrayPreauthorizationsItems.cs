using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListPreauthorizationsForACardResponseArrayPreauthorizationsItems
{
    [JsonProperty("Preauthorization")]
    public ListPreauthorizationsForACardResponseArrayPreauthorizationsItemsPreauthorization? Preauthorization { get; set; }
}
