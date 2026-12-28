using System.Collections.Generic;
using BetterTOS2;
using Game.Interface;
using RolelistOverrides.Utils;
using Server.Shared.Info;
using Server.Shared.Messages;
using Server.Shared.State;
using Server.Shared.State.Chat;
using Services;
using SML;

namespace RolelistOverrides;

class Handler
{
    public static readonly Dictionary<KilledByReason, Role> vanillaKillReasonToRole = new()
    {
        { KilledByReason.VIGILANTE_SHOT, Role.VIGILANTE },
        { KilledByReason.EXECUTED, Role.JAILOR },
        { KilledByReason.ARSONIST_IGNITED, Role.ARSONIST },
        { KilledByReason.SERIALKILLER_ATTACKED, Role.SERIALKILLER },
        { KilledByReason.JESTER_GUILT, Role.JESTER },
        { KilledByReason.BG_DIED_GUARDING, Role.BODYGUARD },
        { KilledByReason.BG_ATTACKED, Role.BODYGUARD },
        { KilledByReason.VETERAN_ATTACKED, Role.VETERAN },
        { KilledByReason.WEREWOLF_ATTACKED, Role.WEREWOLF },
        { KilledByReason.DEPUTY_SHOT, Role.DEPUTY },
        { KilledByReason.CRUSADER_ATTACKED, Role.CRUSADER },
        { KilledByReason.TRAPPER_ATTACKED, Role.TRAPPER },
        { KilledByReason.JINX_ATTACKED, Role.JINX },
        { KilledByReason.PESTILENCE, Role.PESTILENCE },
        { KilledByReason.BERSERKER_ATTACKED, Role.BERSERKER },
        { KilledByReason.PIRATE_ATTACKED, Role.PIRATE },
        { KilledByReason.RITUALIST_ATTACKED, Role.RITUALIST },
        { KilledByReason.WAR_ATTACKED, Role.WAR },
        { KilledByReason.DOOMSAYER_ATTACKED, Role.DOOMSAYER },
        { KilledByReason.SHROUD_ATTACKED, Role.SHROUD },
        { KilledByReason.CONJURER_ATTACKED, Role.CONJURER },
        { KilledByReason.SERIALKILLER_VISITED, Role.SERIALKILLER },
        { KilledByReason.PROSECUTION, Role.PROSECUTOR },
        { KilledByReason.FAMINE, Role.FAMINE },
        { KilledByReason.EXECUTIONER_DOOM, Role.EXECUTIONER },
        { KilledByReason.SCURVY, Role.PIRATE },
        { KilledByReason.BOREDOM, Role.JESTER },
        { KilledByReason.VAMPIRE_ATTACKED, Role.VAMPIRE },
    };

    public static readonly Dictionary<KilledByReason, Role> moddedKillReasonToRole = new()
    {
        { KilledByReason.VIGILANTE_SHOT, RolePlus.VIGILANTE },
        { KilledByReason.EXECUTED, RolePlus.JAILOR },
        { KilledByReason.ARSONIST_IGNITED, RolePlus.ARSONIST },
        { KilledByReason.SERIALKILLER_ATTACKED, RolePlus.SERIAL_KILLER },
        { KilledByReason.JESTER_GUILT, RolePlus.JESTER },
        { KilledByReason.BG_DIED_GUARDING, RolePlus.BODYGUARD },
        { KilledByReason.BG_ATTACKED, RolePlus.BODYGUARD },
        { KilledByReason.VETERAN_ATTACKED, RolePlus.VETERAN },
        { KilledByReason.WEREWOLF_ATTACKED, RolePlus.WEREWOLF },
        { KilledByReason.DEPUTY_SHOT, RolePlus.DEPUTY },
        { KilledByReason.CRUSADER_ATTACKED, RolePlus.CRUSADER },
        { KilledByReason.TRAPPER_ATTACKED, RolePlus.TRAPPER },
        { KilledByReason.JINX_ATTACKED, RolePlus.JINX },
        { KilledByReason.PESTILENCE, RolePlus.PESTILENCE },
        { KilledByReason.BERSERKER_ATTACKED, RolePlus.BERSERKER },
        { KilledByReason.PIRATE_ATTACKED, RolePlus.PIRATE },
        { KilledByReason.RITUALIST_ATTACKED, RolePlus.RITUALIST },
        { KilledByReason.WAR_ATTACKED, RolePlus.WAR },
        { KilledByReason.DOOMSAYER_ATTACKED, RolePlus.DOOMSAYER },
        { KilledByReason.SHROUD_ATTACKED, RolePlus.SHROUD },
        { KilledByReason.CONJURER_ATTACKED, RolePlus.CONJURER },
        { KilledByReason.SERIALKILLER_VISITED, RolePlus.SERIAL_KILLER },
        { KilledByReason.PROSECUTION, RolePlus.PROSECUTOR },
        { KilledByReason.FAMINE, RolePlus.FAMINE },
        { KilledByReason.EXECUTIONER_DOOM, RolePlus.EXECUTIONER },
        { KilledByReason.SCURVY, RolePlus.PIRATE },
        { KilledByReason.BOREDOM, RolePlus.JESTER },
        { KilledByReason.VAMPIRE_ATTACKED, RolePlus.VAMPIRE },
        { (KilledByReason)70, RolePlus.JACKAL },
        { (KilledByReason)71, RolePlus.JACKAL },
        { (KilledByReason)72, RolePlus.INQUISITOR },
    };

    public static readonly List<FactionType> betterTosTeamFactions =
    [
        FactionTypePlus.FROGS,
        FactionTypePlus.LIONS,
        FactionTypePlus.HAWKS,
    ];

    public static List<int> handledPlayers = [];

    public static List<int> autoCrossedSlots = [];

    public static List<int> knownTownTraitors = [];

    public static void Reset()
    {
        handledPlayers.Clear();
        autoCrossedSlots.Clear();
        knownTownTraitors.Clear();
    }

    internal static void HandleKillRecords(List<KillRecord> killRecords)
    {
        if (
            !ModSettings.GetBool("Auto Override Killed")
            && !ModSettings.GetBool("Auto Crossout Killed")
        )
            return;
        if (!RolelistOverrides.CheckPanel())
            return;
        ModLogger.Log("Handling kill records");
        foreach (KillRecord killRecord in killRecords)
        {
            if (handledPlayers.Contains(killRecord.playerId))
            {
                ModLogger.Log($"Skipping kill record for {killRecord.playerId}");
            }
            else
            {
                handledPlayers.Add(killRecord.playerId);
                ModLogger.Log($"Handling kill record for {killRecord.playerId}");

                HandleKillRecordKilled(killRecord, killRecords);
            }
            if (ModSettings.GetBool("Auto Override Killers"))
                HandleKillRecordKillers(killRecord);
        }
    }

    internal static void HandleChatLogMessage(ChatLogMessage message)
    {
        if (!RolelistOverrides.CheckPanel())
            return;
        if (
            message.chatLogEntry is ChatLogGameMessageEntry
            && ModSettings.GetBool("Auto Override Day Abilities")
        )
        {
            ChatLogGameMessageEntry data = message.chatLogEntry as ChatLogGameMessageEntry;
            Role revealedRole = Role.NONE;
            switch (data.messageId)
            {
                case GameFeedbackMessage.MAYOR_REVEAL:
                    revealedRole = Role.MAYOR;
                    break;
                case GameFeedbackMessage.MARSHAL_TRIBUNAL:
                    if (!RolelistOverrides.IsModded())
                        revealedRole = Role.MARSHAL;
                    break;
                case GameFeedbackMessage.FAMINE_HAS_EMERGED:
                    revealedRole = Role.FAMINE;
                    break;
                case GameFeedbackMessage.PESTILENCE_HAS_EMERGED:
                    revealedRole = Role.PESTILENCE;
                    break;
                case GameFeedbackMessage.WAR_HAS_EMERGED:
                    revealedRole = Role.WAR;
                    break;
                case GameFeedbackMessage.DEATH_HAS_EMERGED:
                    revealedRole = Role.DEATH;
                    break;
                case GameFeedbackMessage.BEING_JAILED:
                case GameFeedbackMessage.TEAMMATE_JAILED:
                    revealedRole = Role.JAILOR;
                    break;
                case GameFeedbackMessage.ATTACKED_BY_CONJURER:
                case GameFeedbackMessage.ATTACKED_BY_CONJURER_BUT_DEFENSE_STRONGER:
                    revealedRole = Role.CONJURER;
                    break;
                case GameFeedbackMessage.MONARCH_KNIGHTED_PLAYER:
                    revealedRole = Role.MONARCH;
                    break;
                case GameFeedbackMessage.YOU_ARE_OVERCHARGED:
                    if (!RolelistOverrides.IsModded())
                        revealedRole = Role.CATALYST;
                    break;
                case (GameFeedbackMessage)25:
                    if (RolelistOverrides.IsModded())
                        revealedRole = RolePlus.CATALYST;
                    break;
                case (GameFeedbackMessage)1019:
                    if (RolelistOverrides.IsModded())
                        revealedRole = RolePlus.MARSHAL;
                    break;
                case (GameFeedbackMessage)1021:
                    if (RolelistOverrides.IsModded())
                        revealedRole = RolePlus.JUDGE;
                    break;
                case (GameFeedbackMessage)1032:
                    if (RolelistOverrides.IsModded())
                        revealedRole = RolePlus.STARSPAWN;
                    break;
                case (GameFeedbackMessage)1097:
                    if (RolelistOverrides.IsModded())
                        revealedRole = RolePlus.DEATH;
                    break;
            }
            if (revealedRole != Role.NONE)
                HandleReveal(revealedRole);
        }
    }

    internal static void HandleKillRecordKilled(
        KillRecord killRecord,
        List<KillRecord> allKillRecords
    )
    {
        Role killedRole = killRecord.TrueRole();
        FactionType killedFaction = killRecord.TrueFaction();
        bool ogStoned = false;
        int position = -1;
        ModLogger.Log($"Handling Kill record {killedRole}({killedFaction})");
        if (killedRole == Role.STONED)
        {
            killedRole = Role.MEDUSA;
            ogStoned = true;
        }
        if (!RolelistOverrides.CheckRole(killedRole) || RolelistOverrides.IsRoleBanned(killedRole))
            return;

        if (knownTownTraitors.Contains(killRecord.playerId))
        {
            ModLogger.Log(
                $"Player {killRecord.playerId}({killedRole}) is a Town Traitor, treating them as Town-Aligned for slot-finder"
            );
            killedFaction = FactionType.TOWN;
        }

        ModLogger.Log($"Adding override for {killedRole} on death");
        if (ModSettings.GetBool("Auto Override Killed"))
        {
            position = RolelistOverrides.OverrideRolelistIfRoleCountLessThanDeadCount(
                killedRole,
                killedFaction,
                allKillRecords
            );
            if (
                RolelistOverrides.IsModded()
                && ModSettings.GetBool("[BTOS2] Teams: Override Teams Factions")
                && betterTosTeamFactions.Contains(killedFaction)
            )
            {
                if (position == -1)
                    position = RolelistOverrides.FindValidSlot(killedRole, killedFaction, true);
                if (position == -1)
                    ModLogger.Log(
                        $"Unable to find slot for teams factions override {killedRole}({killedFaction})"
                    );
                ModLogger.Log($"Adding teams faction override for {position} - {killedFaction}");
                RolelistOverrides.OverrideRolelist(killedRole, killedFaction, false, true);
            }
        }

        if (ogStoned || !ModSettings.GetBool("Auto Crossout Killed"))
            return;

        ModLogger.Log($"Adding crossout for {killedRole} on death");
        if (position == -1)
            position = RolelistOverrides.FindValidSlot(killedRole, killedFaction, true, true);
        if (position == -1)
        {
            ModLogger.Log($"Unable to find slot to crossout for {killedRole}({killedFaction})");
            return;
        }

        ModLogger.Log($"Adding crossout for {killedRole} at position {position}");
        RoleListItem roleListItem = RolelistOverrides.Panel.roleListItems[position];

        if (roleListItem.isCrossedOut)
        {
            ModLogger.Log(
                $"Crossout already set for {killedRole} at position {position}, skipping"
            );
            return;
        }
        roleListItem.SetCrossout(true);
        autoCrossedSlots.Add(position);
    }

    internal static void HandleKillRecordKillers(KillRecord killRecord)
    {
        List<KilledByReason> killedByReasons = killRecord.killedByReasons;
        foreach (KilledByReason killReason in killedByReasons)
        {
            Role killerRole = vanillaKillReasonToRole.GetValueOrDefault(killReason, Role.NONE);
            if (RolelistOverrides.IsModded())
                killerRole = moddedKillReasonToRole.GetValueOrDefault(killReason, Role.NONE);

            if (killerRole == Role.NONE)
                continue;
            RolelistOverrides.OverrideRolelistIfNotExist(killerRole);
        }
    }

    internal static void HandleReveal(Role role)
    {
        if (!ModSettings.GetBool("Auto Override Day Abilities"))
            return;
        if (!RolelistOverrides.CheckPanel())
            return;
        ModLogger.Log($"Adding override for {role} on reveal");
        RolelistOverrides.OverrideRolelistIfNotExist(role);
    }

    internal static List<int> FindTownTraitors()
    {
        List<PlayerEffectsObservation> playerEffectsObs = Service.Game.Sim.info.playerEffects;
        List<int> townTraitors = [];
        foreach (PlayerEffectsObservation playerEffectOb in playerEffectsObs)
        {
            int playerEffectPos = playerEffectOb.Data.playerPosition;
            List<EffectType> effects = playerEffectOb.Data.effects;

            if (townTraitors.Contains(playerEffectPos))
                continue;

            if (!RolelistOverrides.IsModded() && effects.Contains(EffectType.TOWN_TRAITOR))
                townTraitors.Add(playerEffectPos);

            if (
                RolelistOverrides.IsModded()
                && (
                    effects.Contains((EffectType)102) // Coven TT
                    || effects.Contains((EffectType)103) // Apoc TT
                    || effects.Contains((EffectType)108) // Egotist Townie
                )
            )
                townTraitors.Add(playerEffectPos);
        }
        return townTraitors;
    }

    internal static void HandleOnGameStart()
    {
        if (
            !ModSettings.GetBool("Auto Override Team & Self")
            && !ModSettings.GetBool("Auto Crossout Team & Self")
        )
            return;

        if (!RolelistOverrides.CheckPanel())
            return;

        knownTownTraitors = FindTownTraitors();

        for (int i = 0; i < RolelistOverrides.Panel.roleListItems.Count; i++)
        {
            Role playerRole = Pepper.GetDiscussionPlayerRoleIfKnown(i);
            FactionType playerFaction = Pepper.GetDiscussionPlayerFactionIfKnown(i);

            if (knownTownTraitors.Contains(i))
            {
                ModLogger.Log(
                    $"Player {i}({playerRole}) is a Town Traitor, treating them as Town-Aligned for slot-finder"
                );
                playerFaction = FactionType.TOWN;
            }

            if (!RolelistOverrides.CheckRole(playerRole))
                continue;

            if (ModSettings.GetBool("Auto Override Team & Self"))
            {
                ModLogger.Log(
                    $"Adding teammate override for player {i}: {playerRole}({playerFaction})"
                );
                int position = RolelistOverrides.OverrideRolelistIfNotExist(
                    playerRole,
                    playerFaction
                );
                if (
                    RolelistOverrides.IsModded()
                    && ModSettings.GetBool("[BTOS2] Teams: Override Teams Factions")
                    && betterTosTeamFactions.Contains(playerFaction)
                )
                {
                    if (position == -1)
                        position = RolelistOverrides.FindValidSlot(playerRole, playerFaction, true);
                    if (position == -1)
                        ModLogger.Log(
                            $"Unable to find teammate slot for teams faction override {playerRole}({playerFaction})"
                        );
                    ModLogger.Log(
                        $"Adding teams faction override for {position} - {playerFaction}"
                    );
                    RolelistOverrides.OverrideRolelist(playerRole, playerFaction, false, true);
                }
            }

            if (ModSettings.GetBool("Auto Crossout Team & Self"))
            {
                if (handledPlayers.Contains(i))
                    continue;
                handledPlayers.Add(i);

                ModLogger.Log($"Adding teammate crossout for {playerRole}");
                int position = RolelistOverrides.FindValidSlot(
                    playerRole,
                    playerFaction,
                    true,
                    true
                );
                if (position == -1)
                {
                    ModLogger.Log($"Unable to find teammate slot {playerRole}({playerFaction})");
                    return;
                }

                ModLogger.Log($"Adding teammate crossout for {playerRole} at position {position}");
                RoleListItem roleListItem = RolelistOverrides.Panel.roleListItems[position];
                roleListItem.SetCrossout(true);
                autoCrossedSlots.Add(position);
            }
        }
    }
}
