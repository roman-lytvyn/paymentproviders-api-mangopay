using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class UpdateARecurringPayInRegistrationRequest
{
    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("Shipping")]
    public ShippingDefaultsBillingUserRequest? Shipping { get; set; }

    [JsonProperty("Billing")]
    public BillingDefaultsShippingUserRequest? Billing { get; set; }

    [JsonProperty("CardId")]
    public string? CardId { get; set; }

    [JsonProperty("PaymentType")]
    public string? PaymentType { get; set; }

    [JsonProperty("PaymentData")]
    public dynamic? PaymentData { get; set; }
}
