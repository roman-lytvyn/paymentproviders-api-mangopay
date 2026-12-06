using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewTheSchemaForARecipientResponseLocalBankTransferOneOf10Nok
{
    [JsonProperty("IBAN")]
    public FieldMetadata? IBAN { get; set; }
}
