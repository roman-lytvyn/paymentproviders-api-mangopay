using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewTheSchemaForARecipientResponseLocalBankTransferOneOf1Cad
{
    [JsonProperty("AccountNumber")]
    public FieldMetadata? AccountNumber { get; set; }

    [JsonProperty("InstitutionNumber")]
    public FieldMetadata? InstitutionNumber { get; set; }

    [JsonProperty("BranchCode")]
    public FieldMetadata? BranchCode { get; set; }

    [JsonProperty("BankName")]
    public FieldMetadata? BankName { get; set; }
}
