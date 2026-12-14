using Sufficit.Identity;
using System;

namespace Sufficit.Telephony
{
    /// <summary>
    ///     Internal operator of portability processes: creates and updates processes of the customers in its
    ///     <see cref="PortabilityManageEntitlement"/> context (all-zero means every customer). Unlike
    ///     <see cref="TelephonyPortabilityEditorRole"/>, it is not meant for customers.
    /// </summary>
    public struct TelephonyPortabilityManagerRole : IRole
    {
        public const string UniqueID = "4a18740d472148e98fe427fda03b9457";

        public const string NormalizedName = "telephony.portability.manager";

        public readonly Guid ID => Guid.Parse(UniqueID);

        public readonly string Name => "Telephony Portability Manager";

        string IRole.NormalizedName => NormalizedName;

        string[] IRole.Filter => new[] { NormalizedName, "gestor de portabilidade" };
    }
}
