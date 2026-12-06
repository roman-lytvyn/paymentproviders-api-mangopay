using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class LegalUserSCAResponse
{
    [JsonProperty("Name")]
    public string? Name { get; set; }

    [JsonProperty("LegalPersonType")]
    public string? LegalPersonType { get; set; }

    [JsonProperty("LegalRepresentative")]
    public LegalRepresentativeResponse? LegalRepresentative { get; set; }

    [JsonProperty("ProofOfRegistration")]
    public string? ProofOfRegistration { get; set; }

    [JsonProperty("ShareholderDeclaration")]
    public string? ShareholderDeclaration { get; set; }

    [JsonProperty("Statute")]
    public string? Statute { get; set; }

    [JsonProperty("CompanyNumber")]
    public string? CompanyNumber { get; set; }

    [JsonProperty("PendingUserAction")]
    public LegalUserScaResponsePendingUserAction? PendingUserAction { get; set; }

    [JsonProperty("HeadquartersAddress")]
    public LegalUserScaResponseHeadquartersAddress? HeadquartersAddress { get; set; }

    [JsonProperty("LegalRepresentativeAddress")]
    public LegalUserScaResponseLegalRepresentativeAddress? LegalRepresentativeAddress { get; set; }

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
