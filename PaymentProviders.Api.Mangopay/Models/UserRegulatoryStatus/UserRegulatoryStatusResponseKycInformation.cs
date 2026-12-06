using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class UserRegulatoryStatusResponseKycInformation
{
    [JsonProperty("LastKycDate")]
    public string? LastKycDate { get; set; }

    [JsonProperty("KycRenewalDeadline")]
    public string? KycRenewalDeadline { get; set; }
}
