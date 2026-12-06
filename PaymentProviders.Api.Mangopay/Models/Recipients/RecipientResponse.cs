using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class RecipientResponse
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("DisplayName")]
    public string? DisplayName { get; set; }

    [JsonProperty("Currency")]
    public string? Currency { get; set; }

    [JsonProperty("Country")]
    public string? Country { get; set; }

    [JsonProperty("UserId")]
    public string? UserId { get; set; }

    [JsonProperty("RecipientScope")]
    public string? RecipientScope { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("ScaContext")]
    public string? ScaContext { get; set; }

    [JsonProperty("RecipientVerificationOfPayee")]
    public RecipientVerificationOfPayee? RecipientVerificationOfPayee { get; set; }

    [JsonProperty("PayoutMethodType")]
    public string? PayoutMethodType { get; set; }

    [JsonProperty("RecipientType")]
    public string? RecipientType { get; set; }

    [JsonProperty("IndividualRecipient")]
    public IndividualRecipientResponse? IndividualRecipient { get; set; }

    [JsonProperty("InternationalBankTransfer")]
    public InternationalBankTransferResponse? InternationalBankTransfer { get; set; }

    [JsonProperty("PendingUserAction")]
    public PendingUserAction? PendingUserAction { get; set; }

    [JsonProperty("BusinessRecipient")]
    public BusinessRecipientResponse? BusinessRecipient { get; set; }

    [JsonProperty("LocalBankTransfer")]
    public LocalBankTransferDetails? LocalBankTransfer { get; set; }
}
