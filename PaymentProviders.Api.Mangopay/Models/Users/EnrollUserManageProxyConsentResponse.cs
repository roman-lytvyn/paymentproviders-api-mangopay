using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class EnrollUserManageProxyConsentResponse
{
    [JsonProperty("PendingUserAction")]
    public PendingUserAction? PendingUserAction { get; set; }
}
