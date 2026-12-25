using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class SimulateBankWireFundingNotificationRequestTransactionDetails
{
    [JsonProperty("DebtorName")]
    public string? DebtorName { get; set; }

    [JsonProperty("DebtorAccount")]
    public string? DebtorAccount { get; set; }

    [JsonProperty("DebtorAgent")]
    public string? DebtorAgent { get; set; }

    [JsonProperty("RemittanceInformationLine1")]
    public string? RemittanceInformationLine1 { get; set; }

    [JsonProperty("RemittanceInformationLine2")]
    public string? RemittanceInformationLine2 { get; set; }

    [JsonProperty("RemittanceInformationLine3")]
    public string? RemittanceInformationLine3 { get; set; }

    [JsonProperty("RemittanceInformationLine4")]
    public string? RemittanceInformationLine4 { get; set; }
}
