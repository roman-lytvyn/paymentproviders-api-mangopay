using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CardRegistrationResponse
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("UserId")]
    public string? UserId { get; set; }

    [JsonProperty("AccessKey")]
    public string? AccessKey { get; set; }

    [JsonProperty("PreregistrationData")]
    public string? PreregistrationData { get; set; }

    [JsonProperty("RegistrationData")]
    public string? RegistrationData { get; set; }

    [JsonProperty("CardId")]
    public string? CardId { get; set; }

    [JsonProperty("CardType")]
    public string? CardType { get; set; }

    [JsonProperty("CardRegistrationURL")]
    public string? CardRegistrationURL { get; set; }

    [JsonProperty("ResultCode")]
    public string? ResultCode { get; set; }

    [JsonProperty("ResultMessage")]
    public string? ResultMessage { get; set; }

    [JsonProperty("Currency")]
    public string? Currency { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }
}
