using Sufficit.Provisioning;
using Xunit;

namespace Sufficit.Identity.Core.Tests;

/// <summary>
///     Pins the keys that replace <c>provisioningadmin</c> (decision 0006). They are
///     persisted in user claims, so a change here is a data migration, not a refactor.
/// </summary>
public class ProvisioningDeviceEntitlementTests
{
    [Fact]
    public void ReadAndWriteKeysFollowTheDomainResourceVerbConvention()
    {
        Assert.Equal("provisioning.device.read", new ProvisioningDeviceReadEntitlement().Key);
        Assert.Equal("provisioning.device.write", new ProvisioningDeviceWriteEntitlement().Key);
    }

    [Fact]
    public void ReadWriteAndLegacyAreDistinctEntitlements()
    {
        var ids = new[]
        {
            new ProvisioningDeviceReadEntitlement().ID,
            new ProvisioningDeviceWriteEntitlement().ID,
            new ProvisioningAdminEntitlement().ID,
        };
        Assert.Equal(ids.Length, ids.Distinct().Count());
        Assert.DoesNotContain(Guid.Empty, ids);
    }

    [Fact]
    public void KeysNeverReuseTheOAuthScopeName()
    {
        // provisioning.manage is the API scope; an entitlement with that key would be ambiguous.
        Assert.NotEqual("provisioning.manage", new ProvisioningDeviceReadEntitlement().Key);
        Assert.NotEqual("provisioning.manage", new ProvisioningDeviceWriteEntitlement().Key);
    }
}
