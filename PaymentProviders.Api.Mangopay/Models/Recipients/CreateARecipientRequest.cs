using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateARecipientRequest
{
    [JsonProperty("DisplayName")]
    public string? DisplayName { get; set; }

    [JsonProperty("Currency")]
    public string? Currency { get; set; }

    [JsonProperty("Country")]
    public string? Country { get; set; }

    [JsonProperty("RecipientScope")]
    public string? RecipientScope { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("ScaContext")]
    public string? ScaContext { get; set; }

    [JsonProperty("PayoutMethodType")]
    public string? PayoutMethodType { get; set; }

    [JsonProperty("RecipientType")]
    public string? RecipientType { get; set; }

    [JsonProperty("IndividualRecipient")]
    public IndividualRecipientRequest? IndividualRecipient { get; set; }

    [JsonProperty("InternationalBankTransfer")]
    public InternationalBankTransferRequest? InternationalBankTransfer { get; set; }

    [JsonProperty("BusinessRecipient")]
    public BusinessRecipientRequest? BusinessRecipient { get; set; }

    [JsonProperty("LocalBankTransfer")]
    public LocalBankTransferRequest? LocalBankTransfer { get; set; }
}
