using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewTheSchemaForARecipientResponseLocalBankTransferOneOf13Sek
{
    [JsonProperty("IBAN")]
    public FieldMetadata? IBAN { get; set; }
}
