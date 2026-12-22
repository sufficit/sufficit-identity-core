using Sufficit.Telephony;

namespace Sufficit.Identity
{
    /// <summary>Read aliases for existing tokens. Only canonical keys are discoverable or written.</summary>
    public static class LegacyEntitlementKeys
    {
        public const string DialPlanUpdate = "dialplanupdate";

        /// <summary>Preserve unknown keys and compare aliases exactly, without changing their scope.</summary>
        public static string Resolve(string key) => key switch
        {
            DialPlanUpdate => DialPlanUpdateEntitlement.NormalizedKey,
            _ => key
        };
    }
}
