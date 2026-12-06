namespace PaymentProviders.Api.Mangopay.Webhooks;

/// <summary>
/// A webhook notification. Mangopay delivers it as a GET request to the URL of the hook with the query parameters
/// <c>EventType</c>, <c>RessourceId</c> and <c>Date</c>; the notification carries no signature, so fetch the resource
/// it names to confirm the event.
/// </summary>
public sealed class MangopayWebhookNotification
{
	/// <summary>The type of the event, for example <c>USER_ACCOUNT_ACTIVATED</c>.</summary>
	public string EventType { get; set; } = "";

	/// <summary>The identifier of the resource the event is about (the <c>RessourceId</c> parameter).</summary>
	public string ResourceId { get; set; } = "";

	/// <summary>The time of the event, from the <c>Date</c> parameter (a Unix timestamp in UTC).</summary>
	public DateTimeOffset Date { get; set; }

	/// <summary>
	/// Reads a notification from the query string of the request, with or without the leading <c>?</c>.
	/// Returns <c>null</c> when a parameter is missing or the date is not a number.
	/// </summary>
	public static MangopayWebhookNotification? Parse(string? query)
	{
		if (string.IsNullOrEmpty(query))
			return null;

		var values = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var pair in query!.TrimStart('?').Split(new[] { '&' }, StringSplitOptions.RemoveEmptyEntries))
		{
			var index = pair.IndexOf('=');
			var name = Uri.UnescapeDataString((index < 0 ? pair : pair.Substring(0, index)).Replace('+', ' '));
			values[name] = index < 0 ? "" : Uri.UnescapeDataString(pair.Substring(index + 1).Replace('+', ' '));
		}

		if (!values.TryGetValue("EventType", out var eventType) || !values.TryGetValue("RessourceId", out var resourceId) ||
			!values.TryGetValue("Date", out var date) || !long.TryParse(date, out var seconds))
			return null;

		return new MangopayWebhookNotification { EventType = eventType, ResourceId = resourceId, Date = DateTimeOffset.FromUnixTimeSeconds(seconds) };
	}
}
