using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAllHooksResponseArrayHooksItems
{
    [JsonProperty("Hook")]
    public ListAllHooksResponseArrayHooksItemsHook? Hook { get; set; }
}
