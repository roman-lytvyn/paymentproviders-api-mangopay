using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class InternationalBankTransferRecipientSchema
{
    [JsonProperty("AccountNumber")]
    public FieldMetadata? AccountNumber { get; set; }

    [JsonProperty("BIC")]
    public FieldMetadata? BIC { get; set; }

    [JsonProperty("FFC")]
    public FieldMetadata? FFC { get; set; }
}
