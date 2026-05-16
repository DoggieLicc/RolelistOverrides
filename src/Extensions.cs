using Game.Interface;
using Server.Shared.State;

namespace RolelistOverrides.Extensions;

// The original RoleDeckSlot "fixes" invalid slots, so we use our own
public class PartialRoleDeckSlot(Role role1, Role role2, FactionType faction1, FactionType faction2)
{
    public Role Role1 = role1;
    public Role Role2 = role2;
    public FactionType Faction1 = faction1;
    public FactionType Faction2 = faction2;

}

public static class RoleListItemExtensions
{
    public static void SetRole(this RoleListItem roleListItem, PartialRoleDeckSlot roleDeckSlot)
    {
        roleListItem.role = roleDeckSlot.Role1;
        roleListItem.role2 = roleDeckSlot.Role2;
        roleListItem.faction = roleDeckSlot.Faction1;
        roleListItem.faction2 = roleDeckSlot.Faction2;
        roleListItem.RefreshLabel();
    }
}