using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAllHooksResponse
{
    [JsonProperty("Array (Hooks)")]
    public List<ListAllHooksResponseArrayHooksItems>? ArrayHooks { get; set; }
}
