using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewAUserSCAResponsePendingUserAction
{
    [JsonProperty("RedirectUrl")]
    public string? RedirectUrl { get; set; }
}
