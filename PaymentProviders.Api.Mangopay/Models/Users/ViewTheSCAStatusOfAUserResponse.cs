using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewTheSCAStatusOfAUserResponse
{
    [JsonProperty("UserStatus")]
    public string? UserStatus { get; set; }

    [JsonProperty("IsEnrolled")]
    public bool? IsEnrolled { get; set; }

    [JsonProperty("LastEnrollmentDate")]
    public string? LastEnrollmentDate { get; set; }

    [JsonProperty("LastConsentCollectionDate")]
    public string? LastConsentCollectionDate { get; set; }

    [JsonProperty("ConsentScope")]
    public ConsentScope? ConsentScope { get; set; }
}
