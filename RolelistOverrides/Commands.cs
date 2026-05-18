using System;
using System.Linq;
using System.Text.RegularExpressions;
using CommandLib.API;
using CommandLib.Util;
using Game.Interface;
using RolelistOverrides.Utils;
using Server.Shared.State;
using TMPro;

namespace RolelistOverrides;

public class ArgumentParser
{
    public static Tuple<Role, FactionType> GetFactionedRole(string[] args)
    {
        string pattern = @"\[\[#(\d+)(?:,(\d+))?\]\]";

        if (args.Length == 0)
            return new(Role.NONE, FactionType.NONE);

        Match match = Regex.Match(args[0], pattern);
        Role role;
        FactionType faction = FactionType.NONE;

        if (match.Success)
        {
            int roleId = int.Parse(match.Groups[1].Value);

            int factionId = match.Groups[2].Success ? int.Parse(match.Groups[2].Value) : 0;

            role = (Role)roleId;
            faction = (FactionType)factionId;

            if (faction == FactionType.NONE && args.Length >= 2)
                faction = NameUtils.NameToFaction(args[1]);

            if (!RolelistOverrides.CheckRole(role) || !RolelistOverrides.CheckFaction(faction))
                return new(Role.NONE, FactionType.NONE);

            return new(role, faction);
        }

        role = NameUtils.NameToRole(args[0]);
        if (args.Length >= 2)
            faction = NameUtils.NameToFaction(args[1]);
        return new(role, faction);
    }
}

public class AddRoleCommand(string name, string[] aliases = null, string harmonyId = null)
    : Command(name, harmonyId, aliases),
        IHelpMessage
{
    public override Tuple<bool, string> Execute(string[] args)
    {
        GamePhase gamePhase = Pepper.GetGamePhase();
        bool markUnconfirmed = false;
        bool doCrossout = false;

        if (gamePhase != GamePhase.PLAY)
            return new(false, "This command is only usable during gameplay");

        if (!RolelistOverrides.CheckPanel())
            return new(false, "The rolelist is empty for some reason (likely replay mod)");

        if (args.Length == 0)
            return new(false, "No role specified.");

        foreach (string arg in args)
        {
            if (arg.Contains("?"))
                markUnconfirmed = true;
            if (arg.Contains("~"))
                doCrossout = true;
        }

        Tuple<Role, FactionType> factionedRole = ArgumentParser.GetFactionedRole(args);
        Role role = factionedRole.Item1;
        FactionType faction = factionedRole.Item2;

        if (!RolelistOverrides.CheckRole(role))
            return new(false, "Invalid role specified (Can't be a bucket)");

        string factionMention = faction != FactionType.NONE ? $",{(int)faction}" : "";
        string roleMention = $"[[#{(int)role}{factionMention}]]";

        if (RolelistOverrides.IsRoleBanned(role))
            return new(false, $"The role {roleMention} is banned.");

        if (RolelistOverrides.overriddenRoles.Count == 0)
            RolelistOverrides.SaveOriginalList();
        int slotNum = RolelistOverrides.OverrideRolelist(
            role,
            faction,
            markUnconfirmed: markUnconfirmed
        );
        if (slotNum == -1)
            return new(false, $"Failed to add {roleMention} override, there were no valid slots");

        if (doCrossout)
            RolelistOverrides.Panel.roleListItems[slotNum].SetCrossout(true);

        string markUnconfstr = markUnconfirmed ? ", marked as unconfirmed" : "";
        string doCrossoutstr = doCrossout ? ", and crossed-out" : "";
        FeedbackHelper.SendFeedbackMessage(
            $"Added {roleMention} override to rolelist at position {slotNum + 1}"
                + markUnconfstr
                + doCrossoutstr
        );

        return new(true, "success");
    }

    public string GetHelpMessage()
    {
        return "<b>/addrole <Role> [Faction] [? / ~] or /ar - Add a role override to the current rolelist";
    }
}

public class ClearRolesCommand(string name, string[] aliases = null, string harmonyId = null)
    : Command(name, harmonyId, aliases),
        IHelpMessage
{
    public override Tuple<bool, string> Execute(string[] args)
    {
        GamePhase gamePhase = Pepper.GetGamePhase();

        if (gamePhase != GamePhase.PLAY)
            return new(false, "This command is only usable during gameplay");

        if (RolelistOverrides.overriddenRoles.Count == 0)
            return new(false, "There are no overrides to clear.");

        RolelistOverrides.overriddenRoles.Clear();
        RolelistOverrides.LoadOriginalList();
        RolelistOverrides.Panel.UpdateRoleList();

        FeedbackHelper.SendFeedbackMessage("Cleared role overrides");

        return new(true, "");
    }

    public string GetHelpMessage()
    {
        return "<b>/clear - Clears all role overrides to reset the rolelist";
    }
}

public class ShowOriginalListCommand(string name, string[] aliases = null, string harmonyId = null)
    : Command(name, harmonyId, aliases),
        IHelpMessage
{
    public override Tuple<bool, string> Execute(string[] args)
    {
        GamePhase gamePhase = Pepper.GetGamePhase();

        if (gamePhase != GamePhase.PLAY)
            return new(false, "This command is only usable during gameplay");

        if (!RolelistOverrides.CheckPanel())
            return new(false, "The rolelist is empty for some reason (likely replay mod)");
        if (RolelistOverrides.originalRoleListItems.Count == 0)
            RolelistOverrides.SaveOriginalList();

        string rlMessage = "Original Rolelist:\n";
        int count = 1;
        foreach (PartialRoleDeckSlot roleDeckSlot in RolelistOverrides.originalRoleListItems)
        {
            string slotMessage =
                $"({count}) [[#{(int)roleDeckSlot.Role1},{(int)roleDeckSlot.Faction1}]]";
            if (roleDeckSlot.Role2 != Role.NONE)
            {
                slotMessage += $" - [[#{(int)roleDeckSlot.Role2},{(int)roleDeckSlot.Faction2}]]";
            }
            foreach (Tuple<Role, int> overriddenRole in RolelistOverrides.overriddenRoles)
            {
                if (overriddenRole.Item2 == count - 1)
                {
                    slotMessage += "*";
                    break;
                }
            }
            rlMessage += slotMessage + "\n";
            count++;
        }

        FeedbackHelper.SendFeedbackMessage(rlMessage.Trim());

        return new(true, "success");
    }

    public string GetHelpMessage()
    {
        return "<b>/showlist or /sl - Show the original list without clearing overrides";
    }
}

public class UndoLastOverrideCommand(string name, string[] aliases = null, string harmonyId = null)
    : Command(name, harmonyId, aliases),
        IHelpMessage
{
    public override Tuple<bool, string> Execute(string[] args)
    {
        GamePhase gamePhase = Pepper.GetGamePhase();

        if (gamePhase != GamePhase.PLAY)
            return new(false, "This command is only usable during gameplay");

        if (RolelistOverrides.overriddenRoles.Count == 0)
            return new(false, "There are no overrides present");

        if (!RolelistOverrides.CheckPanel())
            return new(false, "The rolelist is empty for some reason (likely replay mod)");

        Tuple<Role, int> lastOverride = RolelistOverrides.overriddenRoles.Last();
        RolelistOverrides
            .Panel.roleListItems[lastOverride.Item2]
            .SetRole(RolelistOverrides.originalRoleListItems[lastOverride.Item2]);
        TMP_Text roleLabelText = RolelistOverrides
            .Panel.roleListItems[lastOverride.Item2]
            .roleLabel.GetComponent<TMP_Text>();
        roleLabelText.fontStyle &= ~FontStyles.Italic;

        RolelistOverrides.Panel.roleListItems[lastOverride.Item2].SetCrossout(false);
        RolelistOverrides.Panel.UpdateRoleList();

        FeedbackHelper.SendFeedbackMessage(
            $"Undid last override at position {lastOverride.Item2 + 1}"
        );
        RolelistOverrides.overriddenRoles.RemoveAt(RolelistOverrides.overriddenRoles.Count - 1);

        return new(true, "success");
    }

    public string GetHelpMessage()
    {
        return "<b>/undo - Undo the last override made";
    }
}

public class SetRoleAtPositionCommand(string name, string[] aliases = null, string harmonyId = null)
    : Command(name, harmonyId, aliases),
        IHelpMessage
{
    public override Tuple<bool, string> Execute(string[] args)
    {
        GamePhase gamePhase = Pepper.GetGamePhase();
        int listPosition;
        bool markUnconfirmed = false;
        bool doCrossout = false;

        if (gamePhase != GamePhase.PLAY)
            return new(false, "This command is only usable during gameplay");

        if (!RolelistOverrides.CheckPanel())
            return new(false, "The rolelist is empty for some reason (likely replay mod)");

        if (args.Length == 0)
            return new(false, "Missing two arguments: <role> and <position>");
        if (args.Length == 1)
            return new(false, "Missing argument: <position>");

        try
        {
            listPosition = Int32.Parse(args[1].Trim()) - 1;
        }
        catch
        {
            return new(false, "Second argument is not a valid number");
        }

        foreach (string arg in args)
        {
            if (arg.Contains("?"))
                markUnconfirmed = true;
            if (arg.Contains("~"))
                doCrossout = true;
        }

        if (listPosition < 0 || listPosition >= RolelistOverrides.Panel.roleListItems.Count)
            return new(
                false,
                $"Invalid position: {args[1]} (Can't be under 1 or above list count)"
            );

        Tuple<Role, FactionType> factionedRole = ArgumentParser.GetFactionedRole(args);
        Role role = factionedRole.Item1;

        if (!RolelistOverrides.CheckRole(role))
            return new(false, "Invalid role specified (Can't be a bucket)");

        string roleMention = $"[[#{(int)role}]]";
        string markUnconfstr = markUnconfirmed ? ", marked as unconfirmed" : "";
        string doCrossoutstr = doCrossout ? ", and crossed-out" : "";

        if (doCrossout)
            RolelistOverrides.Panel.roleListItems[listPosition].SetCrossout(true);

        if (RolelistOverrides.IsRoleBanned(role))
            return new(false, $"The role {roleMention} is banned.");

        if (RolelistOverrides.overriddenRoles.Count == 0)
            RolelistOverrides.SaveOriginalList();

        int result = RolelistOverrides.OverrideRolelist(role, listPosition, markUnconfirmed);

        if (result == -1)
            return new(false, $"Unable to add {roleMention} to list at {listPosition + 1}");

        FeedbackHelper.SendFeedbackMessage(
            $"Set {roleMention} override to rolelist at position {listPosition + 1}"
                + markUnconfstr
                + doCrossoutstr
        );

        return new(true, "success");
    }

    public string GetHelpMessage()
    {
        return "<b>/setrole <Role> <Position> [? / ~] or /ar - Add a role override to the current rolelist";
    }
}

public class RemoveRoleCommand(string name, string[] aliases = null, string harmonyId = null)
    : Command(name, harmonyId, aliases),
        IHelpMessage
{
    public override Tuple<bool, string> Execute(string[] args)
    {
        GamePhase gamePhase = Pepper.GetGamePhase();

        if (gamePhase != GamePhase.PLAY)
            return new(false, "This command is only usable during gameplay");
        if (!RolelistOverrides.CheckPanel())
            return new(false, "The rolelist is empty for some reason (likely replay mod)");
        if (RolelistOverrides.overriddenRoles.Count == 0)
            return new(false, "There are no overrides present");
        if (args.Length == 0)
            return new(false, "No role specified.");

        Tuple<Role, FactionType> factionedRole = ArgumentParser.GetFactionedRole(args);
        Role role = factionedRole.Item1;
        FactionType faction = factionedRole.Item2;
        bool success = false;
        int removedPosition = -1;

        string factionMention = faction != FactionType.NONE ? $",{(int)faction}" : "";
        string roleMention = $"[[#{(int)role}{factionMention}]]";

        if (!RolelistOverrides.CheckRole(role))
            return new(false, "Invalid role specified (Can't be a bucket)");
        if (RolelistOverrides.IsRoleBanned(role))
            return new(false, $"The role {roleMention} is banned.");

        foreach (
            Tuple<Role, int> overridenRole in Enumerable.Reverse(RolelistOverrides.overriddenRoles)
        )
        {
            if (!overridenRole.Item1.EquivalentTo(role))
                continue;
            if (faction != FactionType.NONE)
            {
                RoleListItem roleListItem = RolelistOverrides.Panel.roleListItems[
                    overridenRole.Item2
                ];
                if (faction != roleListItem.faction)
                    continue;
            }
            success = RolelistOverrides.RemoveOverride(overridenRole.Item2);
            if (success)
            {
                removedPosition = overridenRole.Item2;
                break;
            }
        }

        if (!success)
            return new(false, $"Unable to find an override to remove for {roleMention}");
        FeedbackHelper.SendFeedbackMessage(
            $"Removed override for {roleMention} at position {removedPosition + 1}"
        );

        return new(true, "success");
    }

    public string GetHelpMessage()
    {
        return "<b>/removerole <Role> [Faction] or /rr - Remove a role override from the rolelist. Specify a faction to only remove an override matching that faction";
    }
}

public class RemoveAtCommand(string name, string[] aliases = null, string harmonyId = null)
    : Command(name, harmonyId, aliases),
        IHelpMessage
{
    public override Tuple<bool, string> Execute(string[] args)
    {
        GamePhase gamePhase = Pepper.GetGamePhase();

        if (gamePhase != GamePhase.PLAY)
            return new(false, "This command is only usable during gameplay");
        if (!RolelistOverrides.CheckPanel())
            return new(false, "The rolelist is empty for some reason (likely replay mod)");
        if (RolelistOverrides.overriddenRoles.Count == 0)
            return new(false, "There are no overrides present");
        if (args.Length == 0)
            return new(false, "No position specified.");

        int position;

        try
        {
            position = Int32.Parse(args[0].Trim()) - 1;
        }
        catch
        {
            return new(false, "Argument is not a valid number");
        }

        bool success = RolelistOverrides.RemoveOverride(position);
        if (!success)
            return new(false, $"Unable to find an override to remove at {position + 1}");
        FeedbackHelper.SendFeedbackMessage($"Removed override at position {position + 1}");

        return new(true, "success");
    }

    public string GetHelpMessage()
    {
        return "<b>/removeat <Position> or /ra - Remove a role override at the list position";
    }
}
