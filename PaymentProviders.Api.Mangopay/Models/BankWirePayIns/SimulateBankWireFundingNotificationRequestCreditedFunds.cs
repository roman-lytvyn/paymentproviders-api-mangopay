using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class SimulateBankWireFundingNotificationRequestCreditedFunds
{
    [JsonProperty("Amount")]
    public long? Amount { get; set; }

    [JsonProperty("Currency")]
    public string? Currency { get; set; }
}
