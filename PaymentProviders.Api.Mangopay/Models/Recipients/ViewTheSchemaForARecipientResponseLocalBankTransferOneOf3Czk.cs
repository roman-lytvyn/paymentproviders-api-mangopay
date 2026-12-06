using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewTheSchemaForARecipientResponseLocalBankTransferOneOf3Czk
{
    [JsonProperty("IBAN")]
    public FieldMetadata? IBAN { get; set; }
}
