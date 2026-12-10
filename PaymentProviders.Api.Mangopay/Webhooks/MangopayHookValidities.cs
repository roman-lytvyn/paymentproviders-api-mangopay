namespace PaymentProviders.Api.Mangopay.Webhooks;

/// <summary>The values of the <c>Validity</c> of a hook.</summary>
public static class MangopayHookValidities
{
	/// <summary>The hook is in working order.</summary>
	public const string Valid = "VALID";

	/// <summary>Mangopay stopped the hook after 100 failed deliveries for its event type.</summary>
	public const string Invalid = "INVALID";
}
