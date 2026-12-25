using PaymentProviders.Api.Mangopay.Webhooks;

namespace PaymentProviders.Api.Mangopay.IntegrationTests;

/// <summary>
/// Real webhooks Mangopay sends for actions the test makes. The test registers the address of a fresh channel of the
/// inbox (see <see cref="WebhookInbox"/>) as a hook, waits for the GET request Mangopay sends and fetches the resource
/// the notification names, because the notification itself is not signed. Skipped when no inbox is configured.
/// </summary>
public class WebhookDeliveryTests : TestsBase
{
	private static readonly TimeSpan Delivery = TimeSpan.FromMinutes(5);

	[Test]
	public async Task KycDocument_SendsKycCreated()
	{
		if (!WebhookInbox.IsConfigured)
			Assert.Ignore("Set WEBHOOK_INBOX_URL and WEBHOOK_INBOX_TOKEN to receive real deliveries.");

		await using var inbox = await WebhookInbox.ConnectAsync("mangopay");
		var hook = Ok(await Api.Webhooks.CreateHookAsync(new CreateAHookRequest { EventType = MangopayWebhookEventTypes.KycCreated, Url = inbox.Url }));
		try
		{
			var userId = await UserIdAsync();
			var document = Ok(await Api.KycDocuments.CreateKycDocumentAsync(userId, new CreateAKYCDocumentRequest { Type = "IDENTITY_PROOF" }));

			var delivery = await inbox.WaitForAsync(candidate =>
			{
				var notification = MangopayWebhookReader.Parse(candidate.Query);
				return notification?.EventType == MangopayWebhookEventTypes.KycCreated && notification.ResourceId == document.Id;
			}, Delivery, MangopayWebhookEventTypes.KycCreated);
			WebhookLimits.Received.Add(MangopayWebhookEventTypes.KycCreated);

			var notification = MangopayWebhookReader.Parse(delivery.Query)!;
			var fetched = Ok(await Api.KycDocuments.GetKycDocumentAsync(notification.ResourceId));
			Assert.That(fetched.Id, Is.EqualTo(document.Id));
		}
		finally
		{
			await Api.Webhooks.UpdateHookAsync(hook.Id!, new UpdateAHookRequest { Status = MangopayHookStatuses.Disabled });
		}
	}
}
