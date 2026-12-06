using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CategorizeALegalUserRequest
{
    [JsonProperty("UserCategory")]
    public string? UserCategory { get; set; }

    [JsonProperty("TermsAndConditionsAccepted")]
    public bool? TermsAndConditionsAccepted { get; set; }

    [JsonProperty("LegalRepresentative")]
    public LegalRepresentativeCategorizeRequest? LegalRepresentative { get; set; }

    [JsonProperty("HeadquartersAddress")]
    public AddressSubPropsRequired? HeadquartersAddress { get; set; }

    [JsonProperty("CompanyNumber")]
    public string? CompanyNumber { get; set; }

    [JsonProperty("ScaContext")]
    public string? ScaContext { get; set; }
}
