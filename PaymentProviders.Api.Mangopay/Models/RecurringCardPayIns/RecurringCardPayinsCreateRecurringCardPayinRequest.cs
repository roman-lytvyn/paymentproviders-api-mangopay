using System;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class RecurringCardPayinsCreateRecurringCardPayinRequest
{
    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("SecureModeReturnURL")]
    public string? SecureModeReturnURL { get; set; }

    [Obsolete("Deprecated by Mangopay.")]
    [JsonProperty("Culture")]
    public string? Culture { get; set; }

    [JsonProperty("StatementDescriptor")]
    public string? StatementDescriptor { get; set; }

    [JsonProperty("BrowserInfo")]
    public BrowserInfo? BrowserInfo { get; set; }

    [JsonProperty("IpAddress")]
    public string? IpAddress { get; set; }

    [JsonProperty("RecurringPayinRegistrationId")]
    public string? RecurringPayinRegistrationId { get; set; }

    [JsonProperty("PreferredCardNetwork")]
    public string? PreferredCardNetwork { get; set; }

    [JsonProperty("PaymentCategory")]
    public string? PaymentCategory { get; set; }

    [JsonProperty("MarketplaceData")]
    public MarketplaceDataRequest? MarketplaceData { get; set; }

    [JsonProperty("DebitedFunds")]
    public CreateARecurringCardPayInMitRequestDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("Fees")]
    public CreateARecurringCardPayInMitRequestFees? Fees { get; set; }
}
