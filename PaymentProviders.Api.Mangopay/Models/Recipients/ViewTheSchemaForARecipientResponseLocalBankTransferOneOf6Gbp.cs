using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewTheSchemaForARecipientResponseLocalBankTransferOneOf6Gbp
{
    [JsonProperty("AccountNumber")]
    public FieldMetadata? AccountNumber { get; set; }

    [JsonProperty("SortCode")]
    public FieldMetadata? SortCode { get; set; }
}
