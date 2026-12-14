using System.Security.Claims;
using Sufficit.Telephony;
using Xunit;

namespace Sufficit.Identity.Core.Tests;

/// <summary>
///     Pins the fail2ban allowlist operator names. They are persisted in user claims and checked by the APIs,
///     so a change here is a data migration, not a refactor.
/// </summary>
public class Fail2BanManageEntitlementTests
{
    [Fact]
    public void Names_follow_the_domain_resource_convention()
    {
        Assert.Equal("telephony.fail2ban.manage", new Fail2BanManageEntitlement().Key);
        Assert.Equal("telephony.fail2ban.manager", TelephonyFail2BanManagerRole.NormalizedName);
    }

    [Fact]
    public void Grant_resolves_to_its_own_manager_role()
    {
        var entitlement = new Fail2BanManageEntitlement();
        Assert.Contains(Entitlement.Enumerator, e => e.ID == entitlement.ID);
        Assert.Contains(Role.Enumerator, r => r.ID == entitlement.IDRole && r.NormalizedName == TelephonyFail2BanManagerRole.NormalizedName);
        Assert.NotEqual(new PortabilityManageEntitlement().ID, entitlement.ID);
    }

    [Fact]
    public void Principal_with_the_grant_is_in_the_manager_role_only()
    {
        var principal = new UserPrincipal(new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.Entitlement, "telephony.fail2ban.manage:00000000000000000000000000000000")], "test")));
        Assert.True(principal.IsInRole(TelephonyFail2BanManagerRole.NormalizedName));
        Assert.False(principal.IsInRole(TelephonyAdminRole.NormalizedName));
        Assert.False(principal.IsInRole(TelephonyPortabilityManagerRole.NormalizedName));
    }
}
