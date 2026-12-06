using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAuthorizationsForAllCountriesResponseArrayAuthorizationsItemsObjectCountryAuthorizationAuthorization
{
    [JsonProperty("BlockUserCreation")]
    public bool? BlockUserCreation { get; set; }

    [JsonProperty("BlockBankAccountCreation")]
    public bool? BlockBankAccountCreation { get; set; }

    [JsonProperty("BlockPayout")]
    public bool? BlockPayout { get; set; }
}
