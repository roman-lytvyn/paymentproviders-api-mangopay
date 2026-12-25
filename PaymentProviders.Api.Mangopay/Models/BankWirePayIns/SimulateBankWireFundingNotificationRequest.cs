using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class SimulateBankWireFundingNotificationRequest
{
    [JsonProperty("CreditedFunds")]
    public SimulateBankWireFundingNotificationRequestCreditedFunds? CreditedFunds { get; set; }

    [JsonProperty("Creditor")]
    public SimulateBankWireFundingNotificationRequestCreditor? Creditor { get; set; }

    [JsonProperty("TransactionDetails")]
    public SimulateBankWireFundingNotificationRequestTransactionDetails? TransactionDetails { get; set; }
}
