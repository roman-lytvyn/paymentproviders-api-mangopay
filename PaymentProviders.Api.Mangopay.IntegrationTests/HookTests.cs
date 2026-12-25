using PaymentProviders.Api.Mangopay.Webhooks;

namespace PaymentProviders.Api.Mangopay.IntegrationTests;

public class HookTests : TestsBase
{
	[Test]
	public async Task Hook_IsCreatedReadUpdatedAndListed()
	{
		var created = Ok(await Api.Webhooks.CreateHookAsync(new CreateAHookRequest
		{
			EventType = MangopayWebhookEventTypes.PayInRefundFailed,
			Url = "https://example.com/mangopay/" + Unique("hook")
		}));
		Assert.That(created.Validity, Is.EqualTo(MangopayHookValidities.Valid));

		var read = Ok(await Api.Webhooks.GetHookAsync(created.Id!));
		Assert.That(read.EventType, Is.EqualTo(MangopayWebhookEventTypes.PayInRefundFailed));

		var updated = Ok(await Api.Webhooks.UpdateHookAsync(created.Id!, new UpdateAHookRequest { Status = MangopayHookStatuses.Disabled }));
		Assert.That(updated.Status, Is.EqualTo(MangopayHookStatuses.Disabled));

		Ok(await Api.Webhooks.ListHooksAsync());
	}

	[Test]
	public async Task Events_AreListed()
	{
		Ok(await Api.Events.ListEventsAsync(MangopayWebhookEventTypes.KycCreated));
	}
}
