using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class NaturalUserSCAResponse
{
    [JsonProperty("FirstName")]
    public string? FirstName { get; set; }

    [JsonProperty("LastName")]
    public string? LastName { get; set; }

    [JsonProperty("Birthday")]
    public long? Birthday { get; set; }

    [JsonProperty("Nationality")]
    public string? Nationality { get; set; }

    [JsonProperty("CountryOfResidence")]
    public string? CountryOfResidence { get; set; }

    [JsonProperty("Occupation")]
    public string? Occupation { get; set; }

    [JsonProperty("IncomeRange")]
    public long? IncomeRange { get; set; }

    [JsonProperty("ProofOfIdentity")]
    public string? ProofOfIdentity { get; set; }

    [JsonProperty("ProofOfAddress")]
    public string? ProofOfAddress { get; set; }

    [JsonProperty("Capacity")]
    public string? Capacity { get; set; }

    [JsonProperty("PhoneNumber")]
    public string? PhoneNumber { get; set; }

    [JsonProperty("PhoneNumberCountry")]
    public string? PhoneNumberCountry { get; set; }

    [JsonProperty("Address")]
    public Address? Address { get; set; }

    [JsonProperty("PendingUserAction")]
    public NaturalUserScaResponsePendingUserAction? PendingUserAction { get; set; }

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
