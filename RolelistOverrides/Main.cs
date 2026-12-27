using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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
using static DogUtils.DogUtils;

namespace RolelistOverrides;

[Mod.SalemMod]
public class RolelistOverrides
{
    public static Assembly betterTos = null;
    public static List<Tuple<Role, int>> overriddenRoles = [];
    public static List<PartialRoleDeckSlot> originalRoleListItems = [];
    private static HudRoleListPanel _panel = null;
    public static readonly List<Role> vanillaOutliers =
    [
        Role.VAMPIRE,
        Role.CURSED_SOUL,
        Role.CATALYST,
        Role.CULTIST,
        Role.PILGRIM,
        Role.COVENITE,
    ];

    public static readonly List<Role> btosOutliers =
    [
        RolePlus.VAMPIRE,
        RolePlus.CURSED_SOUL,
        RolePlus.PIRATE,
        RolePlus.JACKAL,
        RolePlus.CATALYST,
        RolePlus.CULTIST,
    ];

    public static readonly List<FactionType> btosTeamFactions =
    [
        FactionTypePlus.FROGS,
        FactionTypePlus.HAWKS,
        FactionTypePlus.LIONS,
    ];

    public static void Start()
    {
        ModLogger.Log("RolelistOverrides works!");
        CommandRegistry.AddCommand(new AddRoleCommand("addrole", ["ar"]));
        CommandRegistry.AddCommand(new SetRoleAtPositionCommand("setrole", ["sr"]));
        CommandRegistry.AddCommand(new RemoveRoleCommand("removerole", ["rr"]));
        CommandRegistry.AddCommand(new RemoveAtCommand("removeat", ["ra"]));
        CommandRegistry.AddCommand(new ClearRolesCommand("clear"));
        CommandRegistry.AddCommand(new UndoLastOverrideCommand("undo"));
        CommandRegistry.AddCommand(new ShowOriginalListCommand("showlist", ["sl"]));

        betterTos = GetLoadedAssembly("BetterTOS2");
        ModLogger.Log($"Is BetterTOS2 loaded?: {betterTos != null}");
    }

    public static bool IsModded()
    {
        if (betterTos is null || !ModStates.IsEnabled("curtis.tuba.better.tos2"))
            return false;

        Type btosInfo = betterTos.GetType("BetterTOS2.BTOSInfo");
        return (bool)
            btosInfo
                .GetField("IS_MODDED", BindingFlags.Static | BindingFlags.Public)
                .GetValue(null);
    }

    public static HudRoleListPanel Panel
    {
        get
        {
            if (_panel == null)
            {
                foreach (
                    HudRoleListPanel pan in UnityEngine.Object.FindObjectsOfType<HudRoleListPanel>()
                )
                {
                    if (pan.roleListItems.Count > 0 && _panel == null)
                        _panel = pan;
                }
            }
            return _panel;
        }
    }

    public static bool CheckPanel()
    {
        return Panel != null && Panel.roleListItems.Count != 0;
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
            if (Pepper.IsGamePhasePlay() && !hooked)
            {
                hooked = true;
                Service.Game.Sim.simulation.incomingChatLogMessage.OnChanged +=
                    Handler.HandleChatLogMessage;
                Service.Game.Sim.simulation.killRecords.OnChanged += Handler.HandleKillRecords;
                Reset();
                Handler.Reset();
            }
            if (!Pepper.IsGamePhasePlay() && hooked)
            {
                hooked = false;
                Service.Game.Sim.simulation.incomingChatLogMessage.OnChanged -=
                    Handler.HandleChatLogMessage;
                Service.Game.Sim.simulation.killRecords.OnChanged -= Handler.HandleKillRecords;
            }
            if (
                Pepper.IsGamePhasePlay()
                && Pepper.GetCurrentPlayPhase() == PlayPhase.FIRST_DISCUSSION
            )
                Handler.HandleOnGameStart();

            if (Pepper.IsGamePhasePlay() && Pepper.GetCurrentPlayPhase() == PlayPhase.PROSECUTION)
                Handler.HandleReveal(Role.PROSECUTOR);
        }
    }

    public static int CountRolelistRoles(Role role)
    {
        int knownRoleCount = 0;
        int index = -1;
        foreach (RoleListItem roleListItem in Panel.roleListItems)
        {
            index++;
            PartialRoleDeckSlot roleDeckSlot;
            if (roleListItem.faction == FactionType.NONE)
                roleDeckSlot = originalRoleListItems[index];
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
        ModLogger.Log($"Known Role Rolelist count for {role}: {knownRoleCount}");

        return knownRoleCount;
    }

    public static int CountGraveyardRoles(Role role, List<KillRecord> killRecords)
    {
        int deadKnownCount = 0;
        bool amIIncluded = false;
        PlayerIdentityData myIdentity = Pepper.GetMyCurrentIdentity();
        foreach (KillRecord killRecord in killRecords)
        {
            if (killRecord.TrueRole().EquivalentTo(role))
                deadKnownCount++;
            if (killRecord.playerId == myIdentity.position)
                amIIncluded = true;
        }

        if (!amIIncluded && myIdentity.role.EquivalentTo(role))
            deadKnownCount++;

        ModLogger.Log($"Graveyard + Self count for {role}: {deadKnownCount}");

        return deadKnownCount;
    }

    public static int OverrideRolelistIfRoleCountLessThanDeadCount(
        Role role,
        FactionType faction,
        List<KillRecord> killRecords
    )
    {
        if (!CheckPanel())
            return -1;
        if (originalRoleListItems.Count == 0)
            SaveOriginalList();

        int knownRoleCount = CountRolelistRoles(role);
        if (knownRoleCount == 0)
            return OverrideRolelist(role, faction);

        int deadKnownCount = CountGraveyardRoles(role, killRecords);
        if (knownRoleCount < deadKnownCount)
        {
            ModLogger.Log(
                $"Adding duplicate of role {role}({faction}) [{knownRoleCount}rl < {deadKnownCount}gy]"
            );
            return OverrideRolelist(role, faction);
        }
        return -1;
    }

    public static int OverrideRolelistIfNotExist(Role role, FactionType faction = FactionType.NONE)
    {
        if (!CheckPanel())
            return -1;
        if (originalRoleListItems.Count == 0)
            SaveOriginalList();

        int knownRoleCount = CountRolelistRoles(role);

        if (knownRoleCount > 0)
            return -1;

        return OverrideRolelist(role, faction);
    }

    public static int OverrideRolelist(
        Role role,
        FactionType faction = FactionType.NONE,
        bool markUnconfirmed = false,
        bool forceFactionOverride = false
    )
    {
        if (!CheckPanel())
            return -1;
        int position = FindValidSlot(role, faction);
        return OverrideRolelist(role, position, markUnconfirmed, forceFactionOverride, faction);
    }

    public static int OverrideRolelist(
        Role role,
        int position,
        bool markUnconfirmed,
        bool forceFactionOverride,
        FactionType faction
    )
    {
        if (!CheckRoleOrBucket(role))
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

        Role newRole1 = role;
        Role newRole2 = Role.NONE;
        FactionType newFaction1 = FactionType.NONE;
        FactionType newFaction2 = FactionType.NONE;

        RoleBucket roleBucketIn = SharedRoleData.missingRoleBucket;
        SharedRoleData.TryGetRoleBucket(role, out roleBucketIn);

        if (IsModded() && btosTeamFactions.Contains(faction))
            forceFactionOverride = true;

        if (!markUnconfirmed && !(forceFactionOverride && faction != FactionType.NONE))
        {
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
            if (validFaction1 == FactionType.NONE)
            {
                if (roleBucketIn != SharedRoleData.missingRoleBucket)
                {
                    newFaction1 = SharedRoleData
                        .GetRoleData(roleBucketIn.roles.FirstOrDefault())
                        .factionType;
                }
                else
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
        }
        else if (markUnconfirmed)
        {
            ModLogger.Log($"Marking {role}({position}) as unconfirmed");
            newFaction1 = FactionType.NONE;
            newRole2 = Role.NONE;
            newFaction2 = FactionType.NONE;
        }
        else
            newFaction1 = faction;

        ModLogger.Log(
            $"Marking {roleListItems[position].role}({roleListItems[position].faction})-{roleListItems[position].role2}({roleListItems[position].faction2})[{position}] as {newRole1}({newFaction1})-{newRole2}({newFaction2})"
        );
        roleListItems[position]
            .SetRole(new PartialRoleDeckSlot(newRole1, newRole2, newFaction1, newFaction2));

        Panel.UpdateRoleList();

        roleListItem.SetItalics(true);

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
        roleListItems[position].SetItalics(false);

        if (Handler.autoCrossedSlots.Contains(position))
            roleListItems[position].SetCrossout(false);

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
        if (!IsModded())
            return role < Role.ROLE_COUNT;
        return role < RolePlus.ROLE_COUNT;
    }

    public static bool CheckBucket(Role role)
    {
        if (
            (!IsModded() && role == Role.ANY)
            || (IsModded() && (role == RolePlus.ANY || role == RolePlus.FLEXIBLE_ANY))
        )
            return false;

        if ((!IsModded() && role < Role.ROLE_COUNT) || (IsModded() && role < RolePlus.ROLE_COUNT))
            return false;

        return role < (Role)200;
    }

    public static bool CheckRoleOrBucket(Role role) => CheckRole(role) || CheckBucket(role);

    public static bool CheckFaction(FactionType faction)
    {
        if (!IsModded())
            return faction < FactionType.UNKNOWN;
        return faction < FactionTypePlus.FACTION_COUNT;
    }

    public static int FindValidSlot(Role role, FactionType faction, bool noIgnoreSoloRoles = false)
    {
        // Goal: Get the position of a rolelist slot, that the role can spawn in (Not counting if the slot is that role)
        // We also want the most "restrictive" possible slot (prioritize small buckets over big ones)
        if (IsRoleBanned(role))
            return -1;
        List<RoleListItem> roleListItems = Panel.roleListItems;
        List<Tuple<int, int>> validSlotsNCount = [];
        int index = -1;
        ModLogger.Log($"Finding valid slot for {role}({faction})");
        foreach (RoleListItem roleListItem in roleListItems)
        {
            index++;
            int count = 0;
            bool isValid = false;
            PartialRoleDeckSlot roleDeckSlot;
            RoleBucket roleBucket1 = SharedRoleData.missingRoleBucket;
            RoleBucket roleBucket2 = SharedRoleData.missingRoleBucket;
            RoleBucket roleBucketIn = SharedRoleData.missingRoleBucket;
            SharedRoleData.TryGetRoleBucket(role, out roleBucketIn);

            if (originalRoleListItems.Count == 0)
                SaveOriginalList();
            // Get original slot if marked as unconfirmed
            // Intentionally only checking for role, we want to treat unconfirmed buckets normally.
            if (roleListItem.faction == FactionType.NONE && CheckRole(roleListItem.role))
            {
                roleDeckSlot = originalRoleListItems[index];
                if (!roleListItem.role.EquivalentTo(role))
                    count = 100; // High count so other slots get priority
            }
            // Readd faction data of unconf bucket
            else if (roleListItem.faction == FactionType.NONE && CheckBucket(roleListItem.role))
            {
                roleDeckSlot = originalRoleListItems[index] with
                {
                    Role1 = roleListItem.role,
                    Role2 = Role.NONE,
                    Faction2 = FactionType.NONE,
                };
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
            if (roleDeckSlot.Role1.EquivalentTo(roleDeckSlot.Role2) && !noIgnoreSoloRoles)
                continue;
            if (roleDeckSlot.Role1.EquivalentTo(role) && roleDeckSlot.Role2 == Role.NONE)
            {
                if (!noIgnoreSoloRoles || Handler.autoCrossedSlots.Contains(index))
                    continue;
            }
            if (!CheckOutlierValidity(role, roleDeckSlot))
                continue;
            if (roleDeckSlot.Role1.EquivalentTo(role) || roleDeckSlot.Role2.EquivalentTo(role))
            {
                count++;
                isValid = true;
            }

            SharedRoleData.TryGetRoleBucket(roleDeckSlot.Role1, out roleBucket1);
            SharedRoleData.TryGetRoleBucket(roleDeckSlot.Role2, out roleBucket2);

            if (roleBucket1 != SharedRoleData.missingRoleBucket)
            {
                if (
                    roleBucket1.roles.ContainsE(role)
                    || CheckBucketCanFit(roleBucketIn, roleBucket1)
                )
                {
                    isValid = true;
                    foreach (Role bRole in roleBucket1.roles)
                    {
                        if (!IsRoleBanned(bRole))
                            count++;
                    }
                }
            }
            if (roleBucket2 != SharedRoleData.missingRoleBucket)
            {
                if (
                    roleBucket2.roles.ContainsE(role)
                    || CheckBucketCanFit(roleBucketIn, roleBucket2)
                )
                {
                    isValid = true;
                    foreach (Role bRole in roleBucket2.roles)
                    {
                        if (!IsRoleBanned(bRole))
                            count++;
                    }
                }
            }
            if (!IsModded() && vanillaOutliers.Contains(role) && roleDeckSlot.Role1 == Role.ANY)
                isValid = true;
            if (
                IsModded()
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
                if (IsModded() && faction == FactionTypePlus.JACKAL && role != RolePlus.JACKAL)
                    addWrongFactionPenalty = false;
                if (addWrongFactionPenalty)
                {
                    count += 200;
                }
            }
            if (isValid)
                validSlotsNCount.Add(new(index, count));
        }
        if (validSlotsNCount.Count > 0)
        {
            validSlotsNCount.Sort(static (x, y) => x.Item2 - y.Item2);
            return validSlotsNCount[0].Item1;
        }
        ModLogger.Log($"Unable to find valid slot for {role}");
        return -1;
    }

    public static bool CheckOutlierValidity(Role role, PartialRoleDeckSlot slot)
    {
        if (slot.Role1.EquivalentTo(role) || slot.Role2.EquivalentTo(role))
            return true;
        if (!CheckPanel())
            return true;
        List<Role> modifiers = Service.Game.Sim.simulation.roleDeckBuilder.Data.modifierCards;
        if (!IsModded())
        {
            if (!vanillaOutliers.Contains(role))
                return true;

            if (modifiers.Contains(Role.ALL_OUTLIERS))
                return true;

            return false;
        }
        if (!btosOutliers.Contains(role))
            return true;
        if (slot.Role1 == RolePlus.NEUTRAL_SPECIAL || slot.Role2 == RolePlus.NEUTRAL_SPECIAL)
            return true;
        if (modifiers.Contains((Role)231))
            return true;
        return false;
    }

    public static bool CheckBucketCanFit(RoleBucket smallbucket, RoleBucket bigbucket)
    {
        if (
            smallbucket == SharedRoleData.missingRoleBucket
            || bigbucket == SharedRoleData.missingRoleBucket
        )
            return false;

        if (smallbucket == bigbucket)
            return false;

        if (
            (!IsModded() && bigbucket.role == Role.ANY)
            || (
                IsModded()
                && (bigbucket.role == RolePlus.ANY || bigbucket.role == RolePlus.FLEXIBLE_ANY)
            )
        )
            return true;

        if (
            IsModded()
            && bigbucket.role == RolePlus.RANDOM_NEUTRAL
            && (
                smallbucket.role == RolePlus.NEUTRAL_PARIAH
                || smallbucket.role == RolePlus.NEUTRAL_SPECIAL
            )
        )
            return true;

        foreach (Role role in smallbucket.roles)
        {
            if (!bigbucket.roles.ContainsE(role))
                return false;
        }
        return true;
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
            roleListItem.SetItalics(false);
            if (Handler.autoCrossedSlots.Contains(index))
                roleListItem.SetCrossout(false);

            index++;
        }
        overriddenRoles.Clear();
        Panel.UpdateRoleList();
    }
}
