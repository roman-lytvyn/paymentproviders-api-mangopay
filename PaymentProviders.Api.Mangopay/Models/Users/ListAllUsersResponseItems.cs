using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAllUsersResponseItems
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("PersonType")]
    public string? PersonType { get; set; }

    [JsonProperty("Email")]
    public string? Email { get; set; }

    [JsonProperty("KYCLevel")]
    public string? KYCLevel { get; set; }

    [JsonProperty("TermsAndConditionsAccepted")]
    public bool? TermsAndConditionsAccepted { get; set; }

    [JsonProperty("TermsAndConditionsAcceptedDate")]
    public long? TermsAndConditionsAcceptedDate { get; set; }

    [JsonProperty("UserCategory")]
    public string? UserCategory { get; set; }

    [JsonProperty("UserStatus")]
    public string? UserStatus { get; set; }
}
