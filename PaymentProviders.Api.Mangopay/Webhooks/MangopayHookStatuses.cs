namespace PaymentProviders.Api.Mangopay.Webhooks;

/// <summary>The values of the <c>Status</c> of a hook.</summary>
public static class MangopayHookStatuses
{
	/// <summary>The hook sends notifications.</summary>
	public const string Enabled = "ENABLED";

	/// <summary>The hook is switched off.</summary>
	public const string Disabled = "DISABLED";
}
