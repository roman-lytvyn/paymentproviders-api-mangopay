using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class SimulateBankWireFundingNotificationRequestCreditor
{
    [JsonProperty("CreditorAccount")]
    public string? CreditorAccount { get; set; }

    [JsonProperty("CreditorAgent")]
    public List<string>? CreditorAgent { get; set; }
}
