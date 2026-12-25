using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class DeactivateABankingAliasRequest
{
    [JsonProperty("Active")]
    public bool? Active { get; set; }
}
