using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewVirtualAccountAvailabilitiesResponse
{
    [JsonProperty("Collection")]
    public List<VirtualAccountAvailabilityItem>? Collection { get; set; }

    [JsonProperty("UserOwned")]
    public List<VirtualAccountAvailabilityItem>? UserOwned { get; set; }
}
