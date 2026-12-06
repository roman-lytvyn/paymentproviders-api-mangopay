using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewTheSchemaForARecipientResponseLocalBankTransferOneOf0Aud
{
    [JsonProperty("BSB")]
    public FieldMetadata? BSB { get; set; }

    [JsonProperty("AccountNumber")]
    public FieldMetadata? AccountNumber { get; set; }
}
