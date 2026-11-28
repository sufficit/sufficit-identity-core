using Sufficit.Identity;
using System;

namespace Sufficit.Provisioning
{
    /// <summary>
    ///     Consultar aparelhos, extensões e configurações do provisionamento no contexto concedido.
    ///     Um contexto vazio (<see cref="Guid.Empty"/>) vale para todos os clientes.
    /// </summary>
    /// <remarks>Substitui a parte de leitura de <see cref="ProvisioningAdminEntitlement"/> (decisão 0006).</remarks>
    public class ProvisioningDeviceReadEntitlement : Entitlement
    {
        public const string UniqueID = "35e68dcc3fd94e5995dcb15e49638366";
        public const string RoleID = ProvisioningRole.UniqueID;

        public override Guid ID { get; } = Guid.Parse(UniqueID);

        public override Guid IDRole { get; } = Guid.Parse(RoleID);

        public override string Name { get; } = "consultar aparelhos do provisionamento";

        public override string Key { get; } = "provisioning.device.read";
    }
}
