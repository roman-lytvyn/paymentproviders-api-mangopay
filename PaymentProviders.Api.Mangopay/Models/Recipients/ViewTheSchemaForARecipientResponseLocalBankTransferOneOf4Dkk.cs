using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewTheSchemaForARecipientResponseLocalBankTransferOneOf4Dkk
{
    [JsonProperty("IBAN")]
    public FieldMetadata? IBAN { get; set; }
}
