using System;
using System.Collections.Generic;
using BetterTOS2;
using CommandLib.API;
using Game.Interface;
using Game.Simulation;
using HarmonyLib;
using RolelistOverrides.Utils;
using Server.Shared.Info;
using Server.Shared.State;
using Services;
using SML;
using TMPro;

namespace RolelistOverrides;

[Mod.SalemMod]
public class RolelistOverrides
{
    public static List<Tuple<Role, int>> overriddenRoles = [];
    public static List<PartialRoleDeckSlot> originalRoleListItems = [];
    private static HudRoleListPanel _panel = null;

    private static HudGraveyardPanel _gyPanel = null;

    public static List<Role> vanillaOutliers =
    [
        Role.VAMPIRE,
        Role.CURSED_SOUL,
        Role.CATALYST,
        Role.CULTIST,
        Role.PILGRIM,
        Role.COVENITE,
    ];

    public static List<Role> btosOutliers =
    [
        Role.VAMPIRE,
        Role.CURSED_SOUL,
        RolePlus.JACKAL,
        RolePlus.CATALYST,
        RolePlus.CULTIST,
    ];

    public static void Start()
    {
        Console.WriteLine("RolelistOverrides works!");
        CommandRegistry.AddCommand(new AddRoleCommand("addrole", ["ar"]));
        CommandRegistry.AddCommand(new ClearRolesCommand("clear"));
        CommandRegistry.AddCommand(new ShowOriginalListCommand("showlist", ["sl"]));
        CommandRegistry.AddCommand(new UndoLastOverrideCommand("undo"));
        CommandRegistry.AddCommand(new SetRoleAtPositionCommand("setrole", ["sr"]));
        CommandRegistry.AddCommand(new RemoveRoleCommand("removerole", ["rr"]));
        CommandRegistry.AddCommand(new RemoveAtCommand("removeat", ["ra"]));
    }

    public static HudRoleListPanel Panel
    {
        get
        {
            if (_panel is null)
            {
                foreach (
                    HudRoleListPanel pan in UnityEngine.Object.FindObjectsOfType<HudRoleListPanel>()
                )
                {
                    if (pan.roleListItems.Count > 0 && _panel is null)
                        _panel = pan;
                }
            }
            return _panel;
        }
    }

    public static HudGraveyardPanel GYPanel
    {
        get
        {
            if (_gyPanel is null)
            {
                foreach (
                    HudGraveyardPanel pan in UnityEngine.Object.FindObjectsOfType<HudGraveyardPanel>()
                )
                {
                    if (pan.isSetup && _gyPanel is null)
                        _gyPanel = pan;
                }
            }
            return _gyPanel;
        }
    }

    public static bool CheckPanel()
    {
        if (Panel is null || Panel.roleListItems.Count == 0)
            return false;
        return true;
    }

    public static void Reset()
    {
        overriddenRoles.Clear();
        originalRoleListItems.Clear();
        _panel = null;
    }

    [HarmonyPatch(typeof(GameObservations))]
    internal class Hook
    {
        static bool hooked = false;

        [HarmonyPatch("HandleGameInfo")]
        [HarmonyPostfix]
        static void ResetState(GameInfoObservation gameInfoObservation)
        {
            if (gameInfoObservation.Data.gamePhase == GamePhase.PLAY && !hooked)
            {
                hooked = true;
                Service.Game.Sim.simulation.incomingChatLogMessage.OnChanged +=
                    Handler.HandleChatLogMessage;
                Reset();
            }
            if (gameInfoObservation.Data.gamePhase != GamePhase.PLAY && hooked)
            {
                hooked = false;
                Service.Game.Sim.simulation.incomingChatLogMessage.OnChanged -=
                    Handler.HandleChatLogMessage;
            }
            if (
                gameInfoObservation.Data.gamePhase == GamePhase.PLAY
                && gameInfoObservation.Data.playPhase == PlayPhase.FIRST_DISCUSSION
            )
            {
                Handler.HandleOnGameStart();
            }
            if (
                gameInfoObservation.Data.gamePhase == GamePhase.PLAY
                && gameInfoObservation.Data.playPhase == PlayPhase.PROSECUTION
            )
            {
                Handler.HandleReveal(Role.PROSECUTOR);
            }
        }
    }

    public static int OverrideRolelistIfRoleCountLessThanDeadCount(
        Role role,
        FactionType faction = FactionType.NONE
    )
    {
        if (!CheckPanel())
            return -1;
        if (originalRoleListItems.Count == 0)
            SaveOriginalList();
        int knownRoleCount = 0;
        int index = -1;
        foreach (RoleListItem roleListItem in Panel.roleListItems)
        {
            index++;
            PartialRoleDeckSlot roleDeckSlot;
            if (roleListItem.faction == FactionType.NONE)
            {
                roleDeckSlot = originalRoleListItems[index];
            }
            else
            {
                roleDeckSlot = new PartialRoleDeckSlot(
                    roleListItem.role,
                    roleListItem.role2,
                    roleListItem.faction,
                    roleListItem.faction2
                );
            }
            if (roleDeckSlot.Role2 != Role.NONE)
                continue;
            if (roleDeckSlot.Role1.EquivalentTo(role))
                knownRoleCount++;
        }
        if (knownRoleCount == 0)
            return OverrideRolelist(role, faction, false);

        if (GYPanel is null)
        {
            Console.WriteLine("RLO Unable to get graveyard panel");
            return -1;
        }
        int deadKnownCount = 0;
        bool amIIncluded = false;
        PlayerIdentityData myIdentity = Pepper.GetMyCurrentIdentity();
        foreach (GraveyardItem gyItem in GYPanel.graveyardItems)
        {
            KillRecord killRecord = gyItem._mKillRecord;
            if (killRecord.TrueRole().EquivalentTo(role))
                deadKnownCount++;
            if (killRecord.playerId == myIdentity.position)
                amIIncluded = true;
        }

        if (!amIIncluded && myIdentity.role == role)
            deadKnownCount++;

        if (knownRoleCount < deadKnownCount)
        {
            Console.WriteLine(
                $"RLO Adding duplicate of role {role}({faction}) [{knownRoleCount}rl < {deadKnownCount}gy]"
            );
            return OverrideRolelist(role, faction, false);
        }
        return -1;
    }

    public static int OverrideRolelistIfNotExist(Role role, FactionType faction = FactionType.NONE)
    {
        if (!CheckPanel())
            return -1;
        if (originalRoleListItems.Count == 0)
            SaveOriginalList();

        int index = -1;
        foreach (RoleListItem roleListItem in Panel.roleListItems)
        {
            index++;
            PartialRoleDeckSlot roleDeckSlot;
            if (roleListItem.faction == FactionType.NONE)
            {
                roleDeckSlot = originalRoleListItems[index];
            }
            else
            {
                roleDeckSlot = new PartialRoleDeckSlot(
                    roleListItem.role,
                    roleListItem.role2,
                    roleListItem.faction,
                    roleListItem.faction2
                );
            }
            if (roleDeckSlot.Role2 != Role.NONE)
                continue;
            if (roleDeckSlot.Role1.EquivalentTo(role))
                return -1;
        }

        return OverrideRolelist(role, faction, false);
    }

    public static int OverrideRolelist(
        Role role,
        FactionType faction = FactionType.NONE,
        bool markUnconfirmed = false
    )
    {
        if (!CheckPanel())
            return -1;
        int position = FindValidSlot(role, faction);
        return OverrideRolelist(role, position, markUnconfirmed);
    }

    public static int OverrideRolelist(Role role, int position, bool markUnconfirmed)
    {
        if (!CheckRole(role))
            return -1;
        if (IsRoleBanned(role))
            return -1;
        if (!CheckPanel())
            return -1;
        List<RoleListItem> roleListItems = Panel.roleListItems;
        if (position == -1)
            return -1;
        if (originalRoleListItems.Count == 0)
            SaveOriginalList();

        RoleListItem roleListItem = roleListItems[position];
        FactionType validFaction1 = FactionType.NONE;
        FactionType validFaction2 = FactionType.NONE;

        Role newRole1 = Role.NONE;
        Role newRole2 = Role.NONE;
        FactionType newFaction1 = FactionType.NONE;
        FactionType newFaction2 = FactionType.NONE;

        // Get flexed factions of role-buckets if they contain our role
        if (roleListItem.faction != FactionType.NONE)
        {
            SharedRoleData.TryGetRoleBucket(roleListItem.role, out RoleBucket roleBucket1);
            if (roleBucket1 != SharedRoleData.missingRoleBucket)
            {
                if (roleBucket1.roles.ContainsE(role))
                    validFaction1 = roleListItem.faction;
            }
        }
        if (roleListItem.role2 != Role.NONE && roleListItem.faction2 != FactionType.NONE)
        {
            SharedRoleData.TryGetRoleBucket(roleListItem.role2, out RoleBucket roleBucket2);
            if (roleBucket2 != SharedRoleData.missingRoleBucket)
            {
                if (roleBucket2.roles.ContainsE(role))
                    validFaction2 = roleListItem.faction2;
            }
            if (roleListItem.role2.EquivalentTo(role))
                validFaction2 = roleListItem.faction2;
        }

        newRole1 = role;
        newRole2 = Role.NONE;
        newFaction2 = FactionType.NONE;
        if (validFaction1 == FactionType.NONE)
        {
            newFaction1 = SharedRoleData.GetRoleData(role).factionType;
        }
        if (validFaction2 != FactionType.NONE)
            newFaction1 = validFaction2;
        if (validFaction1 != FactionType.NONE)
            newFaction1 = validFaction1;
        if (
            validFaction1 != FactionType.NONE
            && validFaction2 != FactionType.NONE
            && validFaction1 != validFaction2
        )
        {
            newRole2 = role;
            newFaction2 = validFaction2;
        }
        if (markUnconfirmed)
        {
            Console.WriteLine($"RLO Marking {role}({position}) as unconfirmed");
            newFaction1 = FactionType.NONE;
            newRole2 = Role.NONE;
            newFaction2 = FactionType.NONE;
        }

        Console.WriteLine(
            $"RLO Marking {roleListItems[position].role}({roleListItems[position].faction})-{roleListItems[position].role2}({roleListItems[position].faction2}[{position}] as {newRole1}({newFaction1})-{newRole2}({newFaction2})"
        );
        roleListItems[position]
            .SetRole(new PartialRoleDeckSlot(newRole1, newRole2, newFaction1, newFaction2));

        Panel.UpdateRoleList();

        TMP_Text roleLabelText = roleListItem.roleLabel.GetComponent<TMP_Text>();
        roleLabelText.fontStyle |= FontStyles.Italic;

        overriddenRoles.RemoveAll(o => o.Item2 == position);
        overriddenRoles.Add(new(role, position));
        return position;
    }

    public static bool RemoveOverride(int position)
    {
        if (!CheckPanel())
            return false;
        if (position == -1)
            return false;
        List<RoleListItem> roleListItems = Panel.roleListItems;
        if (originalRoleListItems.Count == 0)
            SaveOriginalList();
        if (roleListItems.Count <= position)
            return false;

        PartialRoleDeckSlot roleDeckSlot = originalRoleListItems[position];
        roleListItems[position].SetRole(roleDeckSlot);

        TMP_Text roleLabelText = roleListItems[position].roleLabel.GetComponent<TMP_Text>();
        roleLabelText.fontStyle &= ~FontStyles.Italic;

        overriddenRoles.RemoveAll(o => o.Item2 == position);

        return true;
    }

    public static bool CheckRole(Role role)
    {
        if (role == Role.NONE)
            return false;
        if (
            role == Role.FAMINE
            || role == Role.WAR
            || role == Role.PESTILENCE
            || role == Role.DEATH
        )
            return true;
        if (!BTOSInfo.IS_MODDED)
            return role < Role.ROLE_COUNT;
        return role < RolePlus.ROLE_COUNT;
    }

    public static bool CheckFaction(FactionType faction)
    {
        if (!BTOSInfo.IS_MODDED)
            return faction < FactionType.UNKNOWN;
        return faction < FactionTypePlus.FACTION_COUNT;
    }

    public static int FindValidSlot(Role role, FactionType faction)
    {
        // Goal: Get the position of a rolelist slot, that the role can spawn in (Not counting if the slot is that role)
        // We also want the most "restrictive" possible slot (prioritize small buckets over big ones)
        if (IsRoleBanned(role))
            return -1;
        List<RoleListItem> roleListItems = Panel.roleListItems;
        List<Tuple<int, int>> validSlotsNCount = [];
        int index = -1;
        Console.WriteLine($"RLO Finding valid slot for {role}({faction})");
        foreach (RoleListItem roleListItem in roleListItems)
        {
            index++;
            int count = 0;
            bool isValid = false;

            PartialRoleDeckSlot roleDeckSlot;

            if (originalRoleListItems.Count == 0)
                SaveOriginalList();
            // Get original slot if marked as unconfirmed
            if (roleListItem.faction == FactionType.NONE && CheckRole(roleListItem.role))
            {
                Console.WriteLine($"RLO Using original slot for slot {index}");
                roleDeckSlot = originalRoleListItems[index];
                if (!roleListItem.role.EquivalentTo(role))
                    count = 100; // High count so other slots get priority
            }
            else
            {
                roleDeckSlot = new PartialRoleDeckSlot(
                    roleListItem.role,
                    roleListItem.role2,
                    roleListItem.faction,
                    roleListItem.faction2
                );
            }
            if (roleDeckSlot.Role1.EquivalentTo(roleDeckSlot.Role2))
                continue;
            if (roleDeckSlot.Role1.EquivalentTo(role) && roleDeckSlot.Role2 == Role.NONE)
                continue;
            if (!CheckOutlierValidity(role, roleDeckSlot))
                continue;
            if (roleDeckSlot.Role1.EquivalentTo(role) || roleDeckSlot.Role2.EquivalentTo(role))
            {
                //Console.WriteLine($"RLO Role {role} match for slot {index}");
                count++;
                isValid = true;
            }
            RoleBucket roleBucket1 = SharedRoleData.missingRoleBucket;
            RoleBucket roleBucket2 = SharedRoleData.missingRoleBucket;
            SharedRoleData.TryGetRoleBucket(roleDeckSlot.Role1, out roleBucket1);
            SharedRoleData.TryGetRoleBucket(roleDeckSlot.Role2, out roleBucket2);
            if (roleBucket1 != SharedRoleData.missingRoleBucket)
            {
                if (roleBucket1.roles.ContainsE(role))
                {
                    //Console.WriteLine($"RLO RoleBucket1 {roleBucket1} contains {role} in slot {index}");
                    count += roleBucket1.roles.Count;
                    isValid = true;
                }
            }
            if (roleBucket2 != SharedRoleData.missingRoleBucket)
            {
                if (roleBucket2.roles.ContainsE(role))
                {
                    //Console.WriteLine($"RLO RoleBucket2 {roleBucket2} contains {role} in slot {index}");
                    count += roleBucket2.roles.Count;
                    isValid = true;
                }
            }
            if (
                !BTOSInfo.IS_MODDED
                && vanillaOutliers.Contains(role)
                && roleDeckSlot.Role1 == Role.ANY
            )
                isValid = true;
            if (
                BTOSInfo.IS_MODDED
                && btosOutliers.Contains(role)
                && (
                    roleDeckSlot.Role1 == RolePlus.ANY
                    || roleDeckSlot.Role1 == RolePlus.FLEXIBLE_ANY
                )
            )
                isValid = true;
            // Add high count for slots which don't match the faction
            if (faction != FactionType.NONE)
            {
                bool addWrongFactionPenalty = true;
                if (
                    (roleDeckSlot.Role1.EquivalentTo(role) && roleDeckSlot.Faction1 == faction)
                    || (roleDeckSlot.Role2.EquivalentTo(role) && roleDeckSlot.Faction2 == faction)
                )
                {
                    addWrongFactionPenalty = false;
                }
                if (roleBucket1 != SharedRoleData.missingRoleBucket)
                {
                    if (roleBucket1.roles.ContainsE(role) && roleDeckSlot.Faction1 == faction)
                        addWrongFactionPenalty = false;
                }
                if (roleBucket2 != SharedRoleData.missingRoleBucket)
                {
                    if (roleBucket2.roles.ContainsE(role) && roleDeckSlot.Faction2 == faction)
                        addWrongFactionPenalty = false;
                }
                if (
                    BTOSInfo.IS_MODDED
                    && faction == FactionTypePlus.JACKAL
                    && role != RolePlus.JACKAL
                )
                    addWrongFactionPenalty = false;
                if (addWrongFactionPenalty)
                {
                    count += 200;
                    //Console.WriteLine($"RLO adding Faction Penalty");
                }
            }
            if (isValid)
                validSlotsNCount.Add(new(index, count));
        }
        if (validSlotsNCount.Count > 0)
        {
            validSlotsNCount.Sort((x, y) => x.Item2 - y.Item2);
            return validSlotsNCount[0].Item1;
        }
        Console.WriteLine($"RLO Unable to find valid slot for {role}");
        return -1;
    }

    public static bool CheckOutlierValidity(Role role, PartialRoleDeckSlot slot)
    {
        if (slot.Role1.EquivalentTo(role) || slot.Role2.EquivalentTo(role))
            return true;
        if (!CheckPanel())
            return true;
        List<Role> modifiers = Service.Game.Sim.simulation.roleDeckBuilder.Data.modifierCards;
        if (!BTOSInfo.IS_MODDED)
        {
            if (!vanillaOutliers.Contains(role))
                return true;

            foreach (Role modifier in modifiers)
            {
                if (modifier == Role.ALL_OUTLIERS)
                    return true;
            }
            return false;
        }
        if (!btosOutliers.Contains(role))
            return true;
        if (slot.Role1 == RolePlus.NEUTRAL_SPECIAL || slot.Role2 == RolePlus.NEUTRAL_SPECIAL)
            return true;
        foreach (Role modifier in modifiers)
        {
            if (modifier == (Role)231)
                return true;
        }
        return false;
    }

    public static bool IsRoleBanned(Role role)
    {
        List<RoleDeckSlot> bannedRoleDeckSlots = Service
            .Game
            .Sim
            .simulation
            .roleDeckBuilder
            .Data
            .bannedRoleDeckSlots;
        foreach (RoleDeckSlot bannedRole in bannedRoleDeckSlots)
        {
            if (bannedRole.Role1.EquivalentTo(role))
                return true;
        }
        return false;
    }

    public static void SaveOriginalList()
    {
        originalRoleListItems.Clear();
        foreach (RoleListItem roleListItem in Panel.roleListItems)
        {
            originalRoleListItems.Add(
                new PartialRoleDeckSlot(
                    roleListItem.role,
                    roleListItem.role2,
                    roleListItem.faction,
                    roleListItem.faction2
                )
            );
        }
    }

    public static void LoadOriginalList()
    {
        int index = 0;
        foreach (RoleListItem roleListItem in Panel.roleListItems)
        {
            PartialRoleDeckSlot ogSlot = originalRoleListItems[index];
            roleListItem.SetRole(ogSlot);
            TMP_Text roleLabelText = roleListItem.roleLabel.GetComponent<TMP_Text>();
            roleLabelText.fontStyle &= ~FontStyles.Italic;

            index++;
        }
    }
}
