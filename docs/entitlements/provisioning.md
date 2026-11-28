# Provisioning entitlements

3 entitlement(s). The identifiers below are published constants of
this library, not operational data.

| Key | Type | Name | ID | Self-context |
| --- | --- | --- | --- | --- |
| `provisioningadmin` | `ProvisioningAdminEntitlement` | administrar provisionamento | `2353d73350ff41149626d0120bcc5063` | — |
| `provisioning.device.read` | `ProvisioningDeviceReadEntitlement` | consultar aparelhos do provisionamento | `35e68dcc3fd94e5995dcb15e49638366` | — |
| `provisioning.device.write` | `ProvisioningDeviceWriteEntitlement` | alterar aparelhos do provisionamento | `3d4c6c4720854854ba2ffaa616ff8633` | — |

A *self-context* entitlement resolves an empty stored context to the
principal's own identifier — read the empty value as *their own*, never as
*any*.

See [Entitlements](../entitlements.md) for the value format and comparison
rules.
