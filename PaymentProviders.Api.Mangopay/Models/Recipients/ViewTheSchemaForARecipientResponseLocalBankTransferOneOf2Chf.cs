using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewTheSchemaForARecipientResponseLocalBankTransferOneOf2Chf
{
    [JsonProperty("IBAN")]
    public FieldMetadata? IBAN { get; set; }
}
