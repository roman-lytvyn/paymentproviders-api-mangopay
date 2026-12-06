using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewSupportedBanksForPayByBankResponse
{
    [JsonProperty("SupportedBanks")]
    public ViewSupportedBanksForPayByBankResponseSupportedBanks? SupportedBanks { get; set; }
}
