using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewTheSchemaForARecipientResponseLocalBankTransferOneOf14Sgd
{
    [JsonProperty("BankCode")]
    public FieldMetadata? BankCode { get; set; }

    [JsonProperty("AccountNumber")]
    public FieldMetadata? AccountNumber { get; set; }

    [JsonProperty("BIC")]
    public FieldMetadata? BIC { get; set; }
}
