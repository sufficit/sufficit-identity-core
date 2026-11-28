using Sufficit.Identity;
using System;

namespace Sufficit.Provisioning
{
    /// <summary>
    ///     Cadastrar, alterar, remover e enviar comandos a aparelhos do provisionamento no contexto concedido.
    ///     Um contexto vazio (<see cref="Guid.Empty"/>) vale para todos os clientes.
    /// </summary>
    /// <remarks>
    ///     Não implica leitura: conceda também <see cref="ProvisioningDeviceReadEntitlement"/> (decisão 0006).
    ///     Substitui a parte de escrita de <see cref="ProvisioningAdminEntitlement"/>.
    /// </remarks>
    public class ProvisioningDeviceWriteEntitlement : Entitlement
    {
        public const string UniqueID = "3d4c6c4720854854ba2ffaa616ff8633";
        public const string RoleID = ProvisioningRole.UniqueID;

        public override Guid ID { get; } = Guid.Parse(UniqueID);

        public override Guid IDRole { get; } = Guid.Parse(RoleID);

        public override string Name { get; } = "alterar aparelhos do provisionamento";

        public override string Key { get; } = "provisioning.device.write";
    }
}
