using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewACardResponse
{
    [JsonProperty("ExpirationDate")]
    public string? ExpirationDate { get; set; }

    [JsonProperty("Alias")]
    public string? Alias { get; set; }

    [JsonProperty("CardType")]
    public string? CardType { get; set; }

    [JsonProperty("CardProvider")]
    public string? CardProvider { get; set; }

    [JsonProperty("Country")]
    public string? Country { get; set; }

    [JsonProperty("Product")]
    public string? Product { get; set; }

    [JsonProperty("BankCode")]
    public string? BankCode { get; set; }

    [JsonProperty("Active")]
    public bool? Active { get; set; }

    [JsonProperty("Currency")]
    public string? Currency { get; set; }

    [JsonProperty("Validity")]
    public string? Validity { get; set; }

    [JsonProperty("UserId")]
    public string? UserId { get; set; }

    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("Fingerprint")]
    public string? Fingerprint { get; set; }

    [JsonProperty("CardHolderName")]
    public string? CardHolderName { get; set; }
}
