using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewTheSchemaForARecipientResponseLocalBankTransferOneOf15Try
{
    [JsonProperty("IBAN")]
    public FieldMetadata? IBAN { get; set; }

    [JsonProperty("BeneficiaryIdentificationValue")]
    public FieldMetadata? BeneficiaryIdentificationValue { get; set; }
}
