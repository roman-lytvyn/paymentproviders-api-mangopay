using PaymentProviders.Api.Mangopay.Webhooks;

namespace PaymentProviders.Api.Mangopay.UnitTests;

public class WebhookTests
{
	[TestCase("?EventType=USER_ACCOUNT_ACTIVATED&RessourceId=user_m_01JQVHDG0S0TJP5KFX029211BF&Date=1743627006")]
	[TestCase("EventType=USER_ACCOUNT_ACTIVATED&RessourceId=user_m_01JQVHDG0S0TJP5KFX029211BF&Date=1743627006")]
	public void ReadsTheQuery(string query)
	{
		var notification = MangopayWebhookNotification.Parse(query)!;

		Assert.That(notification.EventType, Is.EqualTo("USER_ACCOUNT_ACTIVATED"));
		Assert.That(notification.ResourceId, Is.EqualTo("user_m_01JQVHDG0S0TJP5KFX029211BF"));
		Assert.That(notification.Date, Is.EqualTo(DateTimeOffset.FromUnixTimeSeconds(1743627006)));
	}

	[TestCase(null)]
	[TestCase("")]
	[TestCase("EventType=PAYIN_NORMAL_SUCCEEDED&Date=1743627006")]
	[TestCase("EventType=PAYIN_NORMAL_SUCCEEDED&RessourceId=payin-1&Date=yesterday")]
	public void ReturnsNullForAnIncompleteQuery(string? query)
	{
		Assert.That(MangopayWebhookNotification.Parse(query), Is.Null);
	}

	[Test]
	public void DecodesEscapedValues()
	{
		var notification = MangopayWebhookNotification.Parse("EventType=PAYIN%5FNORMAL%5FSUCCEEDED&RessourceId=a+b&Date=10")!;

		Assert.That(notification.EventType, Is.EqualTo("PAYIN_NORMAL_SUCCEEDED"));
		Assert.That(notification.ResourceId, Is.EqualTo("a b"));
	}
}
