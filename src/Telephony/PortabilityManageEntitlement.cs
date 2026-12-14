using Sufficit.Identity;
using System;

namespace Sufficit.Telephony
{
    /// <summary>
    ///     Criar e alterar processos de portabilidade como operador interno, no contexto concedido.
    ///     Um contexto vazio (<see cref="Guid.Empty"/>) vale para todos os clientes.
    /// </summary>
    /// <remarks>
    ///     Concede <see cref="TelephonyPortabilityManagerRole"/>. A leitura e o acesso ao cliente do processo
    ///     continuam exigindo <see cref="PortabilityEntitlement"/> no mesmo contexto.
    /// </remarks>
    public class PortabilityManageEntitlement : Entitlement
    {
        public const string UniqueID = "1353228d6891494584be8cc4e2089b35";
        public const string RoleID = TelephonyPortabilityManagerRole.UniqueID;

        public override Guid ID { get; } = Guid.Parse(UniqueID);

        public override Guid IDRole { get; } = Guid.Parse(RoleID);

        public override string Name { get; } = "operar processos de portabilidade";

        public override string Key { get; } = "telephony.portability.manage";
    }
}
