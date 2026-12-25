namespace PaymentProviders.Api.Mangopay.IntegrationTests;

public class WebhookLimitsTests
{
	[Test]
	public void EveryEventTypeOfTheLibraryIsDeliveredOrHasAReason()
	{
		var covered = WebhookLimits.Delivered.Concat(WebhookLimits.Reasons.Keys);
		Assert.That(WebhookLimits.LibraryEventTypes().Where(type => !covered.Contains(type)), Is.Empty);
	}

	[Test]
	public void NoEventTypeIsBothDeliveredAndLimited()
	{
		Assert.That(WebhookLimits.Delivered.Where(WebhookLimits.Reasons.ContainsKey), Is.Empty);
	}
}
