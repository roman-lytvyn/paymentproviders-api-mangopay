namespace PaymentProviders.Api.Mangopay.Webhooks;

/// <summary>
/// A webhook notification. Mangopay delivers it as a GET request to the URL of the hook with the query parameters
/// <c>EventType</c>, <c>RessourceId</c> and <c>Date</c>; the notification carries no signature, so fetch the resource
/// it names to confirm the event. Read it with <see cref="MangopayWebhookReader"/>.
/// </summary>
public sealed class MangopayWebhookNotification
{
	/// <summary>The type of the event, one of <see cref="MangopayWebhookEventTypes"/>.</summary>
	public string EventType { get; set; } = "";

	/// <summary>The identifier of the resource the event is about (the <c>RessourceId</c> parameter).</summary>
	public string ResourceId { get; set; } = "";

	/// <summary>The time of the event, from the <c>Date</c> parameter (a Unix timestamp in UTC).</summary>
	public DateTimeOffset Date { get; set; }
}
