using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class RecurringGooglePayPayinsCreateRecurringGooglePayPayinRequest
{
    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("StatementDescriptor")]
    public string? StatementDescriptor { get; set; }

    [JsonProperty("SecureModeReturnURL")]
    public string? SecureModeReturnURL { get; set; }

    [JsonProperty("IpAddress")]
    public string? IpAddress { get; set; }

    [JsonProperty("BrowserInfo")]
    public BrowserInfo? BrowserInfo { get; set; }

    [JsonProperty("RecurringPayinRegistrationId")]
    public string? RecurringPayinRegistrationId { get; set; }

    [JsonProperty("MarketplaceData")]
    public MarketplaceDataRequest? MarketplaceData { get; set; }

    [JsonProperty("DebitedFunds")]
    public CreateARecurringGooglePayPayInMitRequestDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("Fees")]
    public CreateARecurringGooglePayPayInMitRequestFees? Fees { get; set; }
}
