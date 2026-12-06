using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewTheSchemaForARecipientResponseLocalBankTransferOneOf16Usd
{
    [JsonProperty("AccountNumber")]
    public FieldMetadata? AccountNumber { get; set; }

    [JsonProperty("ABA")]
    public FieldMetadata? ABA { get; set; }

    [JsonProperty("FFC")]
    public FieldMetadata? FFC { get; set; }
}
