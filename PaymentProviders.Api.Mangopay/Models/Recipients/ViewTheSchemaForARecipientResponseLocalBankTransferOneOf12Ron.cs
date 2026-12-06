using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewTheSchemaForARecipientResponseLocalBankTransferOneOf12Ron
{
    [JsonProperty("IBAN")]
    public FieldMetadata? IBAN { get; set; }
}
