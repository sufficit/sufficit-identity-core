using Sufficit.Identity;
using System;

namespace Sufficit.Telephony
{
    /// <summary>
    ///     Manter a lista de endereços que o fail2ban dos servidores de voz nunca bloqueia (operadoras, provedores de
    ///     clientes). A lista vale para toda a plataforma; o contexto concedido deve ser vazio (<see cref="Guid.Empty"/>).
    /// </summary>
    /// <remarks>Concede <see cref="TelephonyFail2BanManagerRole"/>.</remarks>
    public class Fail2BanManageEntitlement : Entitlement
    {
        public const string UniqueID = "a9864649cfc8459f958ffcb5414428e8";
        public const string RoleID = TelephonyFail2BanManagerRole.UniqueID;

        public override Guid ID { get; } = Guid.Parse(UniqueID);

        public override Guid IDRole { get; } = Guid.Parse(RoleID);

        public override string Name { get; } = "manter a lista de exceções do fail2ban";

        public override string Key { get; } = "telephony.fail2ban.manage";
    }
}
