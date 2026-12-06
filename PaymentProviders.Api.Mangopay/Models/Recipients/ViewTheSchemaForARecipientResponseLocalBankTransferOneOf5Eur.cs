using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewTheSchemaForARecipientResponseLocalBankTransferOneOf5Eur
{
    [JsonProperty("IBAN")]
    public FieldMetadata? IBAN { get; set; }
}
