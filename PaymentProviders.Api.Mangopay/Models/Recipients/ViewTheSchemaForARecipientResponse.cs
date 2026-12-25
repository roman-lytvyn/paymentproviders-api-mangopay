using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewTheSchemaForARecipientResponse
{
    [JsonProperty("DisplayName")]
    public DataFormatField? DisplayName { get; set; }

    [JsonProperty("Currency")]
    public DataFormatFieldAllowedValues? Currency { get; set; }

    [JsonProperty("Country")]
    public DataFormatFieldAllowedValues? Country { get; set; }

    [JsonProperty("RecipientType")]
    public DataFormatFieldAllowedValues? RecipientType { get; set; }

    [JsonProperty("PayoutMethodType")]
    public DataFormatFieldAllowedValues? PayoutMethodType { get; set; }

    [JsonProperty("Tag")]
    public DataFormatField? Tag { get; set; }

    [JsonProperty("RecipientScope")]
    public DataFormatFieldAllowedValues? RecipientScope { get; set; }

    [JsonProperty("IndividualRecipient")]
    public ViewTheSchemaForARecipientResponseIndividualRecipient? IndividualRecipient { get; set; }

    [JsonProperty("BusinessRecipient")]
    public ViewTheSchemaForARecipientResponseBusinessRecipient? BusinessRecipient { get; set; }

    [JsonProperty("InternationalBankTransfer")]
    public InternationalBankTransferRecipientSchema? InternationalBankTransfer { get; set; }

    [JsonProperty("LocalBankTransfer")]
    public ViewTheSchemaForARecipientResponseLocalBankTransfer? LocalBankTransfer { get; set; }
}
