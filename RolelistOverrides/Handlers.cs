using System;
using System.Collections.Generic;
using BetterTOS2;
using Server.Shared.Messages;
using Server.Shared.State;
using Server.Shared.State.Chat;
using SML;

namespace RolelistOverrides;

class Handler
{
    public static Dictionary<KilledByReason, Role> vanillaKillReasonToRole = new()
    {
        { KilledByReason.VIGILANTE_SHOT, Role.VIGILANTE },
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
        { KilledByReason.PESTILENCE, Role.PLAGUEBEARER },
        { KilledByReason.BERSERKER_ATTACKED, Role.BERSERKER },
        { KilledByReason.PIRATE_ATTACKED, Role.PIRATE },
        { KilledByReason.RITUALIST_ATTACKED, Role.RITUALIST },
        { KilledByReason.WAR_ATTACKED, Role.BERSERKER },
        { KilledByReason.DOOMSAYER_ATTACKED, Role.DOOMSAYER },
        { KilledByReason.SHROUD_ATTACKED, Role.SHROUD },
        { KilledByReason.CONJURER_ATTACKED, Role.CONJURER },
        { KilledByReason.SERIALKILLER_VISITED, Role.SERIALKILLER },
        { KilledByReason.PROSECUTION, Role.PROSECUTOR },
        { KilledByReason.FAMINE, Role.BAKER },
        { KilledByReason.EXECUTIONER_DOOM, Role.EXECUTIONER },
        { KilledByReason.SCURVY, Role.PIRATE },
        { KilledByReason.BOREDOM, Role.JESTER },
    };

    public static Dictionary<KilledByReason, Role> moddedKillReasonToRole = new()
    {
        { KilledByReason.VIGILANTE_SHOT, RolePlus.VIGILANTE },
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
        { KilledByReason.PESTILENCE, RolePlus.PLAGUEBEARER },
        { KilledByReason.BERSERKER_ATTACKED, RolePlus.BERSERKER },
        { KilledByReason.PIRATE_ATTACKED, RolePlus.PIRATE },
        { KilledByReason.RITUALIST_ATTACKED, RolePlus.RITUALIST },
        { KilledByReason.WAR_ATTACKED, RolePlus.BERSERKER },
        { KilledByReason.DOOMSAYER_ATTACKED, RolePlus.DOOMSAYER },
        { KilledByReason.SHROUD_ATTACKED, RolePlus.SHROUD },
        { KilledByReason.CONJURER_ATTACKED, RolePlus.CONJURER },
        { KilledByReason.SERIALKILLER_VISITED, RolePlus.SERIAL_KILLER },
        { KilledByReason.PROSECUTION, RolePlus.PROSECUTOR },
        { KilledByReason.FAMINE, RolePlus.BAKER },
        { KilledByReason.EXECUTIONER_DOOM, RolePlus.EXECUTIONER },
        { KilledByReason.SCURVY, RolePlus.PIRATE },
        { KilledByReason.BOREDOM, RolePlus.JESTER },
        { (KilledByReason)70, RolePlus.JACKAL },
        { (KilledByReason)71, RolePlus.JACKAL },
        { (KilledByReason)72, RolePlus.INQUISITOR },
    };

    internal static void HandleChatLogMessage(ChatLogMessage message)
    {
        if (message.chatLogEntry is ChatLogWhoDiedEntry)
        {
            ChatLogWhoDiedEntry data = message.chatLogEntry as ChatLogWhoDiedEntry;
            if (ModSettings.GetBool("Auto Override Killed"))
                HandleKillRecordKilled(data.killRecord);
            if (ModSettings.GetBool("Auto Override Killers"))
                HandleKillRecordKillers(data.killRecord);
        }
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
                    if (!BTOSInfo.IS_MODDED)
                        revealedRole = Role.MARSHAL;
                    break;
                case GameFeedbackMessage.FAMINE_HAS_EMERGED:
                    revealedRole = Role.BAKER;
                    break;
                case GameFeedbackMessage.PESTILENCE_HAS_EMERGED:
                    revealedRole = Role.PESTILENCE;
                    break;
                case GameFeedbackMessage.WAR_HAS_EMERGED:
                    revealedRole = Role.BERSERKER;
                    break;
                case GameFeedbackMessage.DEATH_HAS_EMERGED:
                    revealedRole = Role.SOULCOLLECTOR;
                    break;
                case (GameFeedbackMessage)1019:
                    if (BTOSInfo.IS_MODDED)
                        revealedRole = RolePlus.MARSHAL;
                    break;
                case (GameFeedbackMessage)1021:
                    if (BTOSInfo.IS_MODDED)
                        revealedRole = RolePlus.JUDGE;
                    break;
                case (GameFeedbackMessage)1032:
                    if (BTOSInfo.IS_MODDED)
                        revealedRole = RolePlus.STARSPAWN;
                    break;
                case (GameFeedbackMessage)1097:
                    if (BTOSInfo.IS_MODDED)
                        revealedRole = RolePlus.WARLOCK;
                    break;
            }
            if (revealedRole != Role.NONE)
                HandleReveal(revealedRole);
        }
    }

    internal static void HandleKillRecordKilled(KillRecord killRecord)
    {
        Role killedRole = killRecord.playerRole;
        FactionType killedFaction = killRecord.playerFaction;
        if (killRecord.hiddenPlayerRole != Role.NONE && killRecord.hiddenPlayerRole != Role.HIDDEN)
        {
            killedRole = killRecord.hiddenPlayerRole;
        }
        if (
            killRecord.hiddenPlayerFaction != FactionType.NONE
            && killRecord.hiddenPlayerFaction != FactionType.UNKNOWN
        )
        {
            killedFaction = killRecord.hiddenPlayerFaction;
        }
        if (killedRole == Role.STONED)
            killedRole = Role.MEDUSA;
        Console.WriteLine($"RLO Adding override for {killedRole} on death");
        RolelistOverrides.OverrideRolelistIfNotExist(killedRole, killedFaction);
    }

    internal static void HandleKillRecordKillers(KillRecord killRecord)
    {
        List<KilledByReason> killedByReasons = killRecord.killedByReasons;
        foreach (KilledByReason killReason in killedByReasons)
        {
            Role killerRole = vanillaKillReasonToRole.GetValueOrDefault(killReason, Role.NONE);
            if (BTOSInfo.IS_MODDED)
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
        Console.WriteLine($"RLO Adding override for {role} on reveal");
        RolelistOverrides.OverrideRolelistIfNotExist(role);
    }

    internal static void HandleOnGameStart()
    {
        if (!ModSettings.GetBool("Auto Override Team"))
            return;
        if (!RolelistOverrides.CheckPanel())
            return;
        for (int i = 0; i < RolelistOverrides.Panel.roleListItems.Count; i++)
        {
            Role playerRole = Pepper.GetDiscussionPlayerRoleIfKnown(i);
            FactionType playerFaction = Pepper.GetDiscussionPlayerFactionIfKnown(i);
            if (RolelistOverrides.CheckRole(playerRole))
            {
                Console.WriteLine(
                    $"RLO Adding teammate override for player {i}: {playerRole}({playerFaction})"
                );
                RolelistOverrides.OverrideRolelistIfNotExist(playerRole, playerFaction);
            }
        }
    }
}
