using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class RecurringApplePayPayinsCreateRecurringApplePayPayinRequest
{
    [JsonProperty("RecurringPayinRegistrationId")]
    public string? RecurringPayinRegistrationId { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("MarketplaceData")]
    public MarketplaceDataRequest? MarketplaceData { get; set; }

    [JsonProperty("DebitedFunds")]
    public CreateARecurringApplePayPayInMitRequestDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("Fees")]
    public CreateARecurringApplePayPayInMitRequestFees? Fees { get; set; }

    [JsonProperty("StatementDescriptor")]
    public string? StatementDescriptor { get; set; }
}
