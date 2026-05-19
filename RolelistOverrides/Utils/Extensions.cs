using System.Collections.Generic;
using BetterTOS2;
using Game.Interface;
using Server.Shared.State;
using TMPro;

namespace RolelistOverrides.Utils;

// The original RoleDeckSlot "fixes" invalid slots, so we use our own
public class PartialRoleDeckSlot(Role role1, Role role2, FactionType faction1, FactionType faction2)
{
    public Role Role1 = role1;
    public Role Role2 = role2;
    public FactionType Faction1 = faction1;
    public FactionType Faction2 = faction2;
}

public static class CustomExtensions
{
    public static void SetRole(this RoleListItem roleListItem, PartialRoleDeckSlot roleDeckSlot)
    {
        roleListItem.role = roleDeckSlot.Role1;
        roleListItem.role2 = roleDeckSlot.Role2;
        roleListItem.faction = roleDeckSlot.Faction1;
        roleListItem.faction2 = roleDeckSlot.Faction2;
        roleListItem.RefreshLabel();
    }

    public static void SetCrossout(this RoleListItem roleListItem, bool doCrossout)
    {
        roleListItem.isCrossedOut = doCrossout;
        roleListItem.ValidateCrossOut();
    }

    public static void SetItalics(this RoleListItem roleListItem, bool doItalics)
    {
        TMP_Text roleLabelText = roleListItem.roleLabel.GetComponent<TMP_Text>();
        if (doItalics)
            roleLabelText.fontStyle |= FontStyles.Italic;
        else
            roleLabelText.fontStyle &= ~FontStyles.Italic;
    }

    public static bool EquivalentTo(this Role x, Role y)
    {
        if (x == y)
            return true;
        return (x, y) switch
        {
            (Role.BAKER, Role.FAMINE) or (Role.FAMINE, Role.BAKER) => true,
            (Role.PLAGUEBEARER, Role.PESTILENCE) or (Role.PESTILENCE, Role.PLAGUEBEARER) => true,
            (Role.BERSERKER, Role.WAR) or (Role.WAR, Role.BERSERKER) => true,
            (Role.SOULCOLLECTOR, Role.DEATH) or (Role.DEATH, Role.SOULCOLLECTOR) => true,
            (RolePlus.WARLOCK, Role.DEATH) or (Role.DEATH, RolePlus.WARLOCK) => true,
            _ => false,
        };
    }

    public static bool ContainsE(this List<Role> roles, Role role)
    {
        foreach (Role r in roles)
            if (role.EquivalentTo(r))
                return true;
        return false;
    }

    public static Role TrueRole(this KillRecord killRecord)
    {
        if (killRecord.hiddenPlayerRole != Role.NONE && killRecord.hiddenPlayerRole != Role.HIDDEN)
        {
            return killRecord.hiddenPlayerRole;
        }
        return killRecord.playerRole;
    }

    public static FactionType TrueFaction(this KillRecord killRecord)
    {
        if (
            killRecord.hiddenPlayerFaction != FactionType.NONE
            && killRecord.hiddenPlayerFaction != FactionType.UNKNOWN
        )
        {
            return killRecord.hiddenPlayerFaction;
        }
        return killRecord.playerFaction;
    }

    public static string ToChatMention(this Role role, FactionType faction = FactionType.NONE)
    {
        string factionString = faction != FactionType.NONE ? $",{(int)faction}" : "";
        return $"[[#{(int)role}{factionString}]]";
    }
}
