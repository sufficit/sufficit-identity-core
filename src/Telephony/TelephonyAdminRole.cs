using Sufficit.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sufficit.Telephony
{
    public struct TelephonyAdminRole : IRole
    {
        public const string UniqueID = "0a23a38ad4e44b6498fa9cb6a4aaa61f";

        public const string NormalizedName = "telephonyadmin";

        public Guid ID => Guid.Parse(UniqueID);

        public string Name => "Telephony Configuration";

        string IRole.NormalizedName => NormalizedName;

        string[] IRole.Filter => new[] { NormalizedName, "configuração de telefonia", "administrador de telefonia", "Telephony Administrator" };
    }
}
