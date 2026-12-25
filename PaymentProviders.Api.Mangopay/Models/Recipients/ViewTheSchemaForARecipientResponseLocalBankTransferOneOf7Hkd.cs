using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewTheSchemaForARecipientResponseLocalBankTransferOneOf7Hkd
{
    [JsonProperty("BankCode")]
    public FieldMetadata? BankCode { get; set; }

    [JsonProperty("BranchCode")]
    public FieldMetadata? BranchCode { get; set; }

    [JsonProperty("AccountNumber")]
    public FieldMetadata? AccountNumber { get; set; }

    [JsonProperty("BIC")]
    public FieldMetadata? BIC { get; set; }
}
