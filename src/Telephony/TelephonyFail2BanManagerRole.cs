using Sufficit.Identity;
using System;

namespace Sufficit.Telephony
{
    /// <summary>
    ///     Internal operator of the fail2ban allowlist of the voice nodes: adds and removes addresses that fail2ban never
    ///     bans (carriers, customer providers). Granted by <see cref="Fail2BanManageEntitlement"/>; not meant for customers.
    /// </summary>
    public struct TelephonyFail2BanManagerRole : IRole
    {
        public const string UniqueID = "06edd1707d774b59a73d1a4ff045a933";

        public const string NormalizedName = "telephony.fail2ban.manager";

        public readonly Guid ID => Guid.Parse(UniqueID);

        public readonly string Name => "Telephony Fail2Ban Manager";

        string IRole.NormalizedName => NormalizedName;

        string[] IRole.Filter => new[] { NormalizedName, "gestor de fail2ban" };
    }
}
