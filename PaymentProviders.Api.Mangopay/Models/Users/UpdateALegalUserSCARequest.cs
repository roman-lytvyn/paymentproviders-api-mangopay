using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class UpdateALegalUserSCARequest
{
    [JsonProperty("Name")]
    public string? Name { get; set; }

    [JsonProperty("LegalPersonType")]
    public string? LegalPersonType { get; set; }

    [JsonProperty("LegalRepresentative")]
    public UpdateALegalUserSCARequestLegalRepresentative? LegalRepresentative { get; set; }

    [JsonProperty("LegalRepresentativeAddress")]
    public AddressSubPropsRequired? LegalRepresentativeAddress { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("Email")]
    public string? Email { get; set; }

    [JsonProperty("TermsAndConditionsAccepted")]
    public bool? TermsAndConditionsAccepted { get; set; }

    [JsonProperty("UserCategory")]
    public string? UserCategory { get; set; }

    [JsonProperty("CompanyNumber")]
    public string? CompanyNumber { get; set; }

    [JsonProperty("HeadquartersAddress")]
    public UpdateLegalOwnerScaRequestHeadquartersAddress? HeadquartersAddress { get; set; }

    [JsonProperty("ScaContext")]
    public string? ScaContext { get; set; }
}
