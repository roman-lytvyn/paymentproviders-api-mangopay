using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class RetryPscSessionResponse
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("FirstName")]
    public string? FirstName { get; set; }

    [JsonProperty("LastName")]
    public string? LastName { get; set; }

    [JsonProperty("Email")]
    public string? Email { get; set; }

    [JsonProperty("DateOfBirth")]
    public long? DateOfBirth { get; set; }

    [JsonProperty("Country")]
    public string? Country { get; set; }

    [JsonProperty("Nationality")]
    public string? Nationality { get; set; }

    [JsonProperty("PscType")]
    public string? PscType { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("ValidationDate")]
    public long? ValidationDate { get; set; }

    [JsonProperty("HostedUrl")]
    public string? HostedUrl { get; set; }
}
