using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewTheSchemaForARecipientResponseBusinessRecipient
{
    [JsonProperty("BusinessName")]
    public DataFormatField? BusinessName { get; set; }

    [JsonProperty("Address")]
    public AddressRecipientSchema? Address { get; set; }
}
