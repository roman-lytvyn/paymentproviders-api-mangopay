using System.Reflection;
using PaymentProviders.Api.Mangopay.Webhooks;

namespace PaymentProviders.Api.Mangopay.IntegrationTests;

/// <summary>
/// The event types of <see cref="MangopayWebhookEventTypes"/> no test can have delivered by the sandbox, each with
/// the reason. The others are delivered for real, see <see cref="WebhookDeliveryTests"/>.
/// </summary>
public static class WebhookLimits
{
	private static readonly (string Prefix, string Reason)[] Groups =
	{
		("PAYIN_", "Pay-ins and their refunds need a card or a payment the payer completes on a payment page."),
		("PAYOUT_", "Payouts need a wallet funded by a pay-in."),
		("INSTANT_PAYOUT_", "Payouts need a wallet funded by a pay-in."),
		("TRANSFER_", "Transfers need a wallet funded by a pay-in."),
		("KYC_VALIDATION_ASKED", "Submitting a KYC document needs a real identity page."),
		("KYC_SUCCEEDED", "Validation of a KYC document is done by Mangopay staff."),
		("KYC_FAILED", "Validation of a KYC document is done by Mangopay staff."),
		("KYC_OUTDATED", "Validation of a KYC document is done by Mangopay staff."),
		("USER_", "User levels and blocks are set by Mangopay after a review."),
		("UBO_", "UBO declarations belong to legal users, which are reviewed by Mangopay."),
		("DISPUTE_", "Disputes are raised by a cardholder's bank."),
		("MANDATE_", "Mandates need a payer who signs on a Mangopay page."),
	};

	/// <summary>The event types the delivery tests receive.</summary>
	public static IReadOnlyCollection<string> Delivered { get; } = new[]
	{
		MangopayWebhookEventTypes.KycCreated,
	};

	public static IReadOnlyDictionary<string, string> Reasons { get; } = LibraryEventTypes()
		.Where(type => !Delivered.Contains(type))
		.ToDictionary(type => type, type => Groups.First(group => type.StartsWith(group.Prefix, StringComparison.Ordinal)).Reason);

	/// <summary>The event types that were really received during this run.</summary>
	public static System.Collections.Concurrent.ConcurrentBag<string> Received { get; } = new();

	/// <summary>Every event type constant of the library, so that a new one cannot be left out.</summary>
	public static IEnumerable<string> LibraryEventTypes() =>
		typeof(MangopayWebhookEventTypes).GetFields(BindingFlags.Public | BindingFlags.Static).Select(field => (string)field.GetRawConstantValue()!);
}
