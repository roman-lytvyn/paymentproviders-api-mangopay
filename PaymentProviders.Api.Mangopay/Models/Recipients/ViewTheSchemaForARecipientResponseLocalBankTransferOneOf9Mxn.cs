using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewTheSchemaForARecipientResponseLocalBankTransferOneOf9Mxn
{
    [JsonProperty("Clabe")]
    public FieldMetadata? Clabe { get; set; }

    [JsonProperty("BIC")]
    public FieldMetadata? BIC { get; set; }
}
