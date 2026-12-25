using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAnInstantConversionBetweenUserWalletsRequestCreditedFunds
{
    [JsonProperty("Currency")]
    public string? Currency { get; set; }
}
