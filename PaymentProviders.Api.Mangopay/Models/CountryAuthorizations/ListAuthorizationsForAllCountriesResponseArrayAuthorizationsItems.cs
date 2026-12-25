using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAuthorizationsForAllCountriesResponseArrayAuthorizationsItems
{
    [JsonProperty("Object (Country Authorization)")]
    public ListAuthorizationsForAllCountriesResponseArrayAuthorizationsItemsObjectCountryAuthorization? ObjectCountryAuthorization { get; set; }
}
