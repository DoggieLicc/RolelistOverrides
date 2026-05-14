using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;

using SML;
using Services;
using BetterTOS2;
using HarmonyLib;
using Game.Interface;
using Game.Simulation;
using Game.Services;
using Server.Shared.State;
using Server.Shared.Info;

using CommandLib.API;
using CommandLib.Util;

using RolelistOverrides;

namespace RolelistOverrides.Commands;

public class AddRoleCommand(string name, string[] aliases = null, string harmonyId = null) : Command(name, harmonyId, aliases), IHelpMessage
{
    public override Tuple<bool, string> Execute(string[] args)
    {
        GamePhase gamePhase = Pepper.GetGamePhase();
        bool markUnconfirmed = false;

        if (gamePhase != GamePhase.PLAY) return new(false, "This command is only usable during gameplay");

        if (RolelistOverrides.Panel.roleListItems.Count == 0) return new(false, "The rolelist is empty for some reason (likely replay mod)");

        if (args.Length == 0) return new(false, "No role specified.");

        foreach (string arg in args)
        {
            if (arg.Contains("?")) markUnconfirmed = true;
        }
        if (!Regex.IsMatch(args[0], @"\[{2}#\d+\]{2}\Z")) return new(false, "Invalid role format, #Role required");

        Role role = GetRole(args[0]);

        if (!RolelistOverrides.CheckRole(role)) return new(false, "Invalid role specified (Can't be a bucket)");

        string roleMention = $"[[#{(int)role}]]";
        
        if (RolelistOverrides.overriddenRoles.Count == 0) RolelistOverrides.SaveOriginalList();
        int slotNum = RolelistOverrides.OverrideRolelist(role, markUnconfirmed);
        if (slotNum == -1) return new(false, $"Failed to add {roleMention} override, there were no valid slots");

        string markUnconfstr = markUnconfirmed ? ", marked as unconfirmed" : "";
        FeedbackHelper.SendFeedbackMessage($"Added {roleMention} override to rolelist at position {slotNum + 1}" + markUnconfstr);

        RolelistOverrides.overriddenRoles.Add(new(role, slotNum));

        return new(true, "success");
    }

    public Role GetRole(string arg)
    {
        int roleId = Int32.Parse(Regex.Match(arg, @"\d+").Value);
        Role role = (Role)roleId;

        return role;
    }

    public string GetHelpMessage()
    {
        return "<b>/addrole <Role> or /ar - Add a role override to the current rolelist";
    }
}

public class ClearRolesCommand(string name, string[] aliases = null, string harmonyId = null) : Command(name, harmonyId, aliases), IHelpMessage
{
    public override Tuple<bool, string> Execute(string[] args)
    {
        GamePhase gamePhase = Pepper.GetGamePhase();

        if (gamePhase != GamePhase.PLAY) return new(false, "This command is only usable during gameplay");

        if (RolelistOverrides.overriddenRoles.Count == 0) return new(false, "There are no overrides to clear.");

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

public class ShowOriginalListCommand(string name, string[] aliases = null, string harmonyId = null) : Command(name, harmonyId, aliases), IHelpMessage
{
    public override Tuple<bool, string> Execute(string[] args)
    {
        GamePhase gamePhase = Pepper.GetGamePhase();

        if (gamePhase != GamePhase.PLAY) return new(false, "This command is only usable during gameplay");

        if (RolelistOverrides.overriddenRoles.Count == 0) return new(false, "There are no overrides present");

        if (RolelistOverrides.originalRoleListItems.Count == 0) return new(false, "The rolelist is empty for some reason (likely replay mod)");

        string rlMessage = "Original Rolelist:\n";
        foreach (RoleDeckSlot roleDeckSlot in RolelistOverrides.originalRoleListItems)
        {
            string slotMessage = $"[[#{(int)roleDeckSlot.Role1},{(int)roleDeckSlot.Faction1}]]";
            if (roleDeckSlot.Role2 != Role.NONE)
            {
                slotMessage += $" - [[#{(int)roleDeckSlot.Role2},{(int)roleDeckSlot.Faction2}]]";
            }
            rlMessage += slotMessage + "\n";
        }

        FeedbackHelper.SendFeedbackMessage(rlMessage.Trim());

        return new(true, "success");
    }

    public string GetHelpMessage()
    {
        return "<b>/showlist or /sl - Show the original list without clearing overrides";
    }
}

public class UndoLastOverrideCommand(string name, string[] aliases = null, string harmonyId = null) : Command(name, harmonyId, aliases), IHelpMessage
{
    public override Tuple<bool, string> Execute(string[] args)
    {
        GamePhase gamePhase = Pepper.GetGamePhase();

        if (gamePhase != GamePhase.PLAY) return new(false, "This command is only usable during gameplay");

        if (RolelistOverrides.overriddenRoles.Count == 0) return new(false, "There are no overrides present");

        if (RolelistOverrides.originalRoleListItems.Count == 0) return new(false, "The rolelist is empty for some reason (likely replay mod)");

        Tuple<Role, int> lastOverride = RolelistOverrides.overriddenRoles.Last();
        RolelistOverrides.Panel.roleListItems[lastOverride.Item2].SetRole(RolelistOverrides.originalRoleListItems[lastOverride.Item2]);
        RolelistOverrides.Panel.UpdateRoleList();

        FeedbackHelper.SendFeedbackMessage($"Undid last override at position {lastOverride.Item2 + 1}");
        RolelistOverrides.overriddenRoles.RemoveAt(RolelistOverrides.overriddenRoles.Count - 1);

        return new(true, "success");
    }

    public string GetHelpMessage()
    {
        return "<b>/undo - Undo the last override made";
    }
}

public class SetRoleAtPositionCommand(string name, string[] aliases = null, string harmonyId = null) : Command(name, harmonyId, aliases), IHelpMessage
{
    public override Tuple<bool, string> Execute(string[] args)
    {
        GamePhase gamePhase = Pepper.GetGamePhase();
        int listPosition;
        bool markUnconfirmed = false;

        if (gamePhase != GamePhase.PLAY) return new(false, "This command is only usable during gameplay");

        if (RolelistOverrides.Panel.roleListItems.Count == 0) return new(false, "The rolelist is empty for some reason (likely replay mod)");

        if (args.Length == 0) return new(false, "Missing two arguments: <role> and <position>");
        if (args.Length == 1) return new(false, "Missing argument: <position>");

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
            if (arg.Contains("?")) markUnconfirmed = true;
        }

        if (listPosition < 0 || listPosition >= RolelistOverrides.Panel.roleListItems.Count) return new(false, $"Invalid position: {args[1]} (Can't be under 1 or above list count)");

        if (!Regex.IsMatch(args[0], @"\[{2}#\d+\]{2}\Z")) return new(false, "Invalid role format, #Role required");
        Role role = GetRole(args[0]);

        if (!RolelistOverrides.CheckRole(role)) return new(false, "Invalid role specified (Can't be a bucket)");

        string roleMention = $"[[#{(int)role}]]";
        string markUnconfstr = markUnconfirmed ? ", marked as unconfirmed" : "";

        if (RolelistOverrides.overriddenRoles.Count == 0) RolelistOverrides.SaveOriginalList();

        int result = RolelistOverrides.OverrideRolelist(role, listPosition, markUnconfirmed);

        if (result == -1) return new(false, $"Unable to add {roleMention} to list at {listPosition+1}");

        FeedbackHelper.SendFeedbackMessage($"Set {roleMention} override to rolelist at position {listPosition + 1}" + markUnconfstr);
        RolelistOverrides.overriddenRoles.Add(new(role, listPosition));

        return new(true, "success");
    }

    public Role GetRole(string arg)
    {
        int roleId = Int32.Parse(Regex.Match(arg, @"\d+").Value);
        Role role = (Role)roleId;

        return role;
    }

    public string GetHelpMessage()
    {
        return "<b>/setrole <role> <positon> or /sr - Set a role at a specific position on the rolelist";
    }
}
