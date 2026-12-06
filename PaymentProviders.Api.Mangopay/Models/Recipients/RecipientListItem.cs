using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class RecipientListItem
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("DisplayName")]
    public string? DisplayName { get; set; }

    [JsonProperty("PayoutMethodType")]
    public string? PayoutMethodType { get; set; }

    [JsonProperty("RecipientType")]
    public string? RecipientType { get; set; }

    [JsonProperty("Currency")]
    public string? Currency { get; set; }

    [JsonProperty("Country")]
    public string? Country { get; set; }

    [JsonProperty("UserId")]
    public string? UserId { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("RecipientScope")]
    public string? RecipientScope { get; set; }
}
