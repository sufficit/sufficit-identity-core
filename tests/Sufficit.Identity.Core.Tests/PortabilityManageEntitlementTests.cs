using System.Linq;
using System.Security.Claims;
using Sufficit.Telephony;
using Xunit;

namespace Sufficit.Identity.Core.Tests;

/// <summary>
///     Pins the internal portability operator names. They are persisted in user claims and checked by
///     the APIs, so a change here is a data migration, not a refactor.
/// </summary>
public class PortabilityManageEntitlementTests
{
    [Fact]
    public void Names_follow_the_domain_resource_convention()
    {
        Assert.Equal("telephony.portability.manage", new PortabilityManageEntitlement().Key);
        Assert.Equal("telephony.portability.manager", TelephonyPortabilityManagerRole.NormalizedName);
    }

    [Fact]
    public void Grant_resolves_to_the_manager_role_and_is_distinct_from_the_customer_editor()
    {
        var entitlement = new PortabilityManageEntitlement();
        Assert.Contains(Entitlement.Enumerator, e => e.ID == entitlement.ID);
        Assert.Contains(Role.Enumerator, r => r.ID == entitlement.IDRole && r.NormalizedName == TelephonyPortabilityManagerRole.NormalizedName);
        Assert.NotEqual(new PortabilityEntitlement().ID, entitlement.ID);
        Assert.NotEqual(new PortabilityEntitlement().IDRole, entitlement.IDRole);
    }

    [Fact]
    public void Principal_with_the_grant_is_in_the_manager_role_only()
    {
        var principal = new UserPrincipal(new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.Entitlement, "telephony.portability.manage:00000000000000000000000000000000")], "test")));
        Assert.True(principal.IsInRole(TelephonyPortabilityManagerRole.NormalizedName));
        Assert.False(principal.IsInRole(TelephonyPortabilityEditorRole.NormalizedName));
        Assert.False(principal.IsInRole(TelephonyAdminRole.NormalizedName));
    }
}
