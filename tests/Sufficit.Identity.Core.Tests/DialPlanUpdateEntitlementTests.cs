using System.Security.Claims;
using Sufficit.Telephony;
using Xunit;

namespace Sufficit.Identity.Core.Tests;

public sealed class DialPlanUpdateEntitlementTests
{
    private const string Key = "telephony.dialplan.update";
    private static readonly Guid Customer = Guid.Parse("ab123456-1234-5678-9abc-123456789abc");

    [Fact]
    public void Catalogue_publishes_one_key_with_the_original_id_and_editor_role()
    {
        var grant = Assert.Single(Entitlement.Enumerator.OfType<DialPlanUpdateEntitlement>());
        Assert.Equal(Key, grant.Key);
        Assert.Equal(Guid.Parse("2c248f08-08d8-4396-9d52-83525366486d"), grant.ID);
        Assert.Equal(Guid.Parse("e9099691-e1c7-498a-b3d6-364d01582176"), grant.IDRole);
        Assert.DoesNotContain(Entitlement.Enumerator, item => item.Key == "dialplanupdate");
    }

    [Theory]
    [InlineData(ClaimTypes.Entitlement, Key)]
    [InlineData(ClaimTypes.Directive, Key)]
    [InlineData(ClaimTypes.Entitlement, "dialplanupdate")]
    [InlineData(ClaimTypes.Directive, "dialplanupdate")]
    public void Both_spellings_resolve_only_in_the_granted_context(string type, string key)
    {
        var user = new UserPrincipal(new ClaimsIdentity([new Claim(type, $"{key}:{Customer:N}")], "fixture"));
        Assert.True(user.HasPolicy<DialPlanUpdateEntitlement>(Customer));
        Assert.False(user.HasPolicy<DialPlanUpdateEntitlement>(Guid.NewGuid()));
        Assert.False(user.HasPolicy<TelephonyAdminEntitlement>(Customer));
        Assert.True(user.IsInRole(TelephonyDialPlanEditorRole.NormalizedName));
        Assert.Equal(Key, Assert.Single(user.GetUserPolicies()).Entitlement.Key);
    }

    [Fact]
    public void Mixed_token_has_one_effective_grant()
    {
        var user = new UserPrincipal(new ClaimsIdentity([
            new Claim(ClaimTypes.Entitlement, $"[\"{Key}:{Customer:D}\",\"dialplanupdate:{Customer:N}\"]"),
            new Claim(ClaimTypes.Directive, $"dialplanupdate:{Customer:D}")], "fixture"));
        Assert.Single(user.Policies);
        Assert.Equal(Customer, Assert.Single(user.HasEntitlement<DialPlanUpdateEntitlement>()));
    }

    [Theory]
    [InlineData("telephony.dialplan.editor")]
    [InlineData("telephony.dialplan.update.extra")]
    [InlineData("dialplanupdate2")]
    [InlineData("telephonyXdialplanXupdate")]
    public void Other_keys_are_not_aliases(string key)
    {
        Assert.Throws<ArgumentException>(() => Utils.ToUserPolicy(key, Customer.ToString()));
    }
}
