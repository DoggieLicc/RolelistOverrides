using System;
using System.Collections.Generic;

using SML;
using TMPro;
using BetterTOS2;
using HarmonyLib;
using Game.Interface;
using Game.Simulation;
using Server.Shared.State;
using Server.Shared.Info;
using Server.Shared.Messages;
using Server.Shared.State.Chat;
using Shared.Chat;

using CommandLib.Util;

namespace RolelistOverrides.Handlers;

class Handler
{
    internal static void HandleChatLogMessage(ChatLogMessage message)
    {
        if (message.chatLogEntry is ChatLogWhoDiedEntry && ModSettings.GetBool("Auto Override Killed"))
        {
            ChatLogWhoDiedEntry data = message.chatLogEntry as ChatLogWhoDiedEntry;
            HandleKillRecord(data.killRecord);
        }
        if (message.chatLogEntry is ChatLogGameMessageEntry && ModSettings.GetBool("Auto Override Reveals"))
        {
            ChatLogGameMessageEntry data = message.chatLogEntry as ChatLogGameMessageEntry;
            Role revealedRole = Role.NONE;
            switch (data.messageId)
            {
                case GameFeedbackMessage.MAYOR_REVEAL:
                    revealedRole = Role.MAYOR;
                    break;
                case GameFeedbackMessage.MARSHAL_TRIBUNAL:
                    if (!BTOSInfo.IS_MODDED) revealedRole = Role.MARSHAL;
                    break;
                case (GameFeedbackMessage)1019:
                    if (!BTOSInfo.IS_MODDED) revealedRole = RolePlus.MARSHAL;
                    break;
            }
            if (revealedRole != Role.NONE) HandleRole(revealedRole);
        }
    }

    internal static void HandleKillRecord(KillRecord killRecord)
    {
        Role killedRole = killRecord.playerRole;
        FactionType killedFaction = killRecord.playerFaction;
        if (killRecord.hiddenPlayerRole != Role.NONE && killRecord.hiddenPlayerRole != Role.HIDDEN)
        {
            killedRole = killRecord.hiddenPlayerRole;
        }
        if (killRecord.hiddenPlayerFaction != FactionType.NONE && killRecord.hiddenPlayerFaction != FactionType.UNKNOWN)
        {
            killedFaction = killRecord.hiddenPlayerFaction;
        }
        Console.WriteLine($"RLO Adding override for {killedRole} on death");
        RolelistOverrides.OverrideRolelistIfNotExist(killedRole, killedFaction);
    }

    internal static void HandleRole(Role role)
    {
        if (RolelistOverrides.Panel is null || RolelistOverrides.Panel.roleListItems.Count == 0) return;
        Console.WriteLine($"RLO Adding override for {role} on reveal");
        RolelistOverrides.OverrideRolelistIfNotExist(role);
    }

    internal static void HandleOnGameStart()
    {
        if (!ModSettings.GetBool("Auto Override Team")) return;
        if (RolelistOverrides.Panel is null || RolelistOverrides.Panel.roleListItems.Count == 0) return;
        for (int i = 0; i < RolelistOverrides.Panel.roleListItems.Count; i++)
        {
            Role playerRole = Pepper.GetDiscussionPlayerRoleIfKnown(i);
            FactionType playerFaction = Pepper.GetDiscussionPlayerFactionIfKnown(i);
            if (RolelistOverrides.CheckRole(playerRole))
            {
                Console.WriteLine($"RLO Adding teammate override for player {i}: {playerRole}({playerFaction})");
                RolelistOverrides.OverrideRolelistIfNotExist(playerRole, playerFaction);
            }
        }
    }
}
