using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAnInstantConversionBetweenClientWalletsRequestCreditedFunds
{
    [JsonProperty("Currency")]
    public string? Currency { get; set; }
}
