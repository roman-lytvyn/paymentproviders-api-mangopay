using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewPayoutMethodsResponse
{
    [JsonProperty("AvailablePayoutMethods")]
    public List<string>? AvailablePayoutMethods { get; set; }
}
