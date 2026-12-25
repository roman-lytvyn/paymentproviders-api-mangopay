using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewTheSchemaForARecipientResponseLocalBankTransferOneOf8Huf
{
    [JsonProperty("IBAN")]
    public FieldMetadata? IBAN { get; set; }
}
