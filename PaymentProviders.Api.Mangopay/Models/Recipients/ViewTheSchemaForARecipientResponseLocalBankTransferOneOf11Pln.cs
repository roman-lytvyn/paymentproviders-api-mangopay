using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewTheSchemaForARecipientResponseLocalBankTransferOneOf11Pln
{
    [JsonProperty("IBAN")]
    public FieldMetadata? IBAN { get; set; }
}
