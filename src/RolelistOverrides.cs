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


namespace RolelistOverrides;

[Mod.SalemMod]
public class RolelistOverrides
{
    public static List<Tuple<Role, int>>  overriddenRoles = new List<Tuple<Role, int>>();
    public static List<RoleDeckSlot> originalRoleListItems = new List<RoleDeckSlot>();
    private static HudRoleListPanel _panel = null;

    public static void Start()
    {
        Console.WriteLine("RolelistOverrides works!");
        CommandRegistry.AddCommand(new AddRoleCommand("addrole", ["ar"]));
        CommandRegistry.AddCommand(new ClearRolesCommand("clear"));
        CommandRegistry.AddCommand(new ShowOriginalListCommand("showlist", ["sl"]));
        CommandRegistry.AddCommand(new UndoLastOverrideCommand("undo"));
    }

    public static HudRoleListPanel Panel
    {
        get
        {
            if (_panel is null)
            {
                foreach (HudRoleListPanel pan in UnityEngine.Object.FindObjectsOfType<HudRoleListPanel>())
                {
                    if (pan.roleListItems.Count > 0 && _panel is null) _panel = pan;
                }
            }
            return _panel;
        }
    }

    public static void Reset()
    {
        overriddenRoles.Clear();
        originalRoleListItems.Clear();
        _panel = null;
    }

    [HarmonyPatch(typeof(GameObservations))]
    internal class Cleaner
    {
        [HarmonyPatch("HandleGameInfo")]
        [HarmonyPostfix]
        static void ResetState(GameInfoObservation gameInfoObservation)
        {
            if (gameInfoObservation.Data.gamePhase != GamePhase.PLAY)
            {
                RolelistOverrides.Reset();
            }
        }
    }

    public class AddRoleCommand(string name, string[] aliases = null, string harmonyId = null) : Command(name, harmonyId, aliases), IHelpMessage
    {
        public override Tuple<bool, string> Execute(string[] args)
        {
            GamePhase gamePhase = Pepper.GetGamePhase();

            if (gamePhase != GamePhase.PLAY) return new(false, "This command is only usable during gameplay");

            if (Panel.roleListItems.Count == 0) return new(false, "The rolelist is empty for some reason (likely replay mod)");

            if (args.Length == 0) return new(false, "No role specified.");
            if (!Regex.IsMatch(args[0], @"\[{2}#\d+\]{2}\Z")) return new(false, "Invalid role format, #Role required");

            Role role = GetRole(args);

            if (!CheckRole(role)) return new(false, "Invalid role specified (Can't be a bucket)");

            string roleMention = $"[[#{(int)role}]]";
            
            int slotNum = OverrideRolelist(role);
            if (slotNum == -1) return new(false, $"Failed to add {roleMention} override, there were no valid slots");
            FeedbackHelper.SendFeedbackMessage($"Added {roleMention} override to rolelist at position {slotNum + 1}");

            if (overriddenRoles.Count == 0) SaveOriginalList();
            overriddenRoles.Add(new(role, slotNum));

            return new(true, "success");
        }

        public Role GetRole(string[] args)
        {
            int roleId = Int32.Parse(Regex.Match(args[0], @"\d+").Value);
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

            if (overriddenRoles.Count == 0) return new(false, "There are no overrides to clear.");

            overriddenRoles.Clear();
            LoadOriginalList();
            Panel.UpdateRoleList();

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

            if (overriddenRoles.Count == 0) return new(false, "There are no overrides present");

            if (originalRoleListItems.Count == 0) return new(false, "The rolelist is empty for some reason (likely replay mod)");

            string rlMessage = "Original Rolelist:\n";
            foreach (RoleDeckSlot roleDeckSlot in originalRoleListItems)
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

            if (overriddenRoles.Count == 0) return new(false, "There are no overrides present");

            if (originalRoleListItems.Count == 0) return new(false, "The rolelist is empty for some reason (likely replay mod)");

            Tuple<Role, int> lastOverride = overriddenRoles.Last();
            Panel.roleListItems[lastOverride.Item2].SetRole(originalRoleListItems[lastOverride.Item2]);
            Panel.UpdateRoleList();

            FeedbackHelper.SendFeedbackMessage($"Undid last override at position {lastOverride.Item2 + 1}");
            overriddenRoles.RemoveAt(overriddenRoles.Count - 1);

            return new(true, "success");
        }

        public string GetHelpMessage()
        {
            return "<b>/undo - Undo the last override made";
        }
    }

    public static int OverrideRolelist(Role role)
    {
        if (Panel is null) return -1;
        List<RoleListItem> roleListItems = Panel.roleListItems;
        int slotNum = FindValidSlot(role);
        if (slotNum == -1) return -1;
        RoleListItem roleListItem = roleListItems[slotNum];
        FactionType validFaction1 = FactionType.NONE;
        FactionType validFaction2 = FactionType.NONE;
        RoleBucket roleBucket1 = SharedRoleData.missingRoleBucket;
        RoleBucket roleBucket2 = SharedRoleData.missingRoleBucket;
        if (roleListItem.faction != FactionType.NONE)
        {
            SharedRoleData.TryGetRoleBucket(roleListItem.role, out roleBucket1);
            if (roleBucket1 != SharedRoleData.missingRoleBucket)
            {
                if (roleBucket1.roles.Contains(role)) validFaction1 = roleListItem.faction;
            }
        }
        if (roleListItem.role2 != Role.NONE && roleListItem.faction2 != FactionType.NONE)
        {
            SharedRoleData.TryGetRoleBucket(roleListItem.role2, out roleBucket2);
            if (roleBucket2 != SharedRoleData.missingRoleBucket)
            {
                if (roleBucket2.roles.Contains(role)) validFaction2 = roleListItem.faction2;
            }
        }
        roleListItem.role = role;
        roleListItem.role2 = Role.NONE;
        roleListItem.faction2 = FactionType.NONE;
        if (roleListItem.faction == FactionType.NONE)
        {
            roleListItem.faction = SharedRoleData.GetRoleData(role).factionType;
        }
        if (validFaction2 != FactionType.NONE) roleListItem.faction = validFaction2;
        if (validFaction1 != FactionType.NONE) roleListItem.faction = validFaction1;
        if (validFaction1 != FactionType.NONE && validFaction2 != FactionType.NONE && validFaction1 != validFaction2)
        {
            roleListItem.role2 = role;
            roleListItem.faction2 = validFaction2;
        }
        Panel.UpdateRoleList();
        return slotNum;
    }

    public static bool CheckRole(Role role)
    {
        if (role == Role.NONE) return false;
        if (role == Role.FAMINE || role == Role.WAR || role == Role.PESTILENCE || role == Role.DEATH) return true;
        if (!BTOSInfo.IS_MODDED)
        {
            if (role < Role.ROLE_COUNT) return true;
            return false;
        }
        if (role < RolePlus.ROLE_COUNT) return true;
        return false;
    }

    public static int FindValidSlot(Role role)
    {
        // Goal: Get the position of a rolelist slot, that the role can spawn in (Not counting if the slot is that role)
        // We also want the most "restrictive" possible slot (prioritize small buckets over big ones)
        List<RoleListItem> roleListItems = Panel.roleListItems;
        List<Tuple<int, int>> validSlotsNCount = new List<Tuple<int, int>>();
        int index = -1;
        foreach (RoleListItem roleListItem in roleListItems)
        {
            index++;
            if (roleListItem.role == roleListItem.role2) continue;
            if (roleListItem.role == role && roleListItem.role2 == Role.NONE) continue;
            int count = 0;
            if (roleListItem.role == role || roleListItem.role2 == role) count++;
            RoleBucket roleBucket1 = SharedRoleData.missingRoleBucket;
            RoleBucket roleBucket2 = SharedRoleData.missingRoleBucket;
            SharedRoleData.TryGetRoleBucket(roleListItem.role, out roleBucket1);
            SharedRoleData.TryGetRoleBucket(roleListItem.role2, out roleBucket2);
            if (roleBucket1 != SharedRoleData.missingRoleBucket)
            {
                if (roleBucket1.roles.Contains(role)) count += roleBucket1.roles.Count;
            }
            if (roleBucket2 != SharedRoleData.missingRoleBucket)
            {
                if (roleBucket2.roles.Contains(role)) count += roleBucket2.roles.Count;
            }
            if (count > 0) validSlotsNCount.Add(new(index, count));
        }
        if (validSlotsNCount.Count > 0)
        {
            validSlotsNCount.Sort((x, y) => x.Item2 - y.Item2);
            return validSlotsNCount[0].Item1;
        }
        return -1;
    }

    public static void SaveOriginalList()
    {
        originalRoleListItems.Clear();
        foreach (RoleListItem roleListItem in Panel.roleListItems)
        {
            originalRoleListItems.Add(new RoleDeckSlot(roleListItem.role, roleListItem.role2, roleListItem.faction, roleListItem.faction2));
        }
    }
    public static void LoadOriginalList()
    {
        int index = 0;
        foreach (RoleListItem roleListItem in Panel.roleListItems)
        {
            RoleDeckSlot ogSlot = originalRoleListItems[index];
            roleListItem.SetRole(ogSlot);
            index++;
        }
    }
}