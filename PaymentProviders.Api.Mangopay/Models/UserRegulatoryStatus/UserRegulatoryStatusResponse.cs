using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class UserRegulatoryStatusResponse
{
    [JsonProperty("ActionCode")]
    public string? ActionCode { get; set; }

    [JsonProperty("ScopeBlocked")]
    public UserRegulatoryStatusResponseScopeBlocked? ScopeBlocked { get; set; }

    [JsonProperty("KycInformation")]
    public UserRegulatoryStatusResponseKycInformation? KycInformation { get; set; }

    [JsonProperty("Id")]
    public string? Id { get; set; }
}
