using System;
using BetterTOS2;
using Server.Shared.State;

namespace RolelistOverrides.Utils;

public class NameUtils
{
    private static Role VanillaNameToRole(string name) =>
        name switch
        {
            "ADMIRER" => Role.ADMIRER,
            "AMNESIAC" => Role.AMNESIAC,
            "BODYGUARD" => Role.BODYGUARD,
            "CLERIC" => Role.CLERIC,
            "CORONER" => Role.CORONER,
            "CRUSADER" => Role.CRUSADER,
            "DEPUTY" => Role.DEPUTY,
            "INVESTIGATOR" => Role.INVESTIGATOR,
            "JAILOR" => Role.JAILOR,
            "LOOKOUT" => Role.LOOKOUT,
            "MARSHAL" => Role.MARSHAL,
            "MAYOR" => Role.MAYOR,
            "MONARCH" => Role.MONARCH,
            "ORACLE" => Role.ORACLE,
            "PROSECUTOR" => Role.PROSECUTOR,
            "PSYCHIC" => Role.PSYCHIC,
            "RETRIBUTIONIST" => Role.RETRIBUTIONIST,
            "SEER" => Role.SEER,
            "SHERIFF" => Role.SHERIFF,
            "SOCIALITE" => Role.SOCIALITE,
            "SPY" => Role.SPY,
            "TAVERNKEEPER" => Role.TAVERNKEEPER,
            "TRACKER" => Role.TRACKER,
            "TRAPPER" => Role.TRAPPER,
            "TRICKSTER" => Role.TRICKSTER,
            "VETERAN" => Role.VETERAN,
            "VIGILANTE" => Role.VIGILANTE,
            "CONJURER" => Role.CONJURER,
            "ARCHMAGE" => Role.COVENLEADER,
            "DREAMWEAVER" => Role.DREAMWEAVER,
            "ENCHANTER" => Role.ENCHANTER,
            "HEXMASTER" => Role.HEXMASTER,
            "ILLUSIONIST" => Role.ILLUSIONIST,
            "JINX" => Role.JINX,
            "MEDUSA" => Role.MEDUSA,
            "NECROMANCER" => Role.NECROMANCER,
            "POISONER" => Role.POISONER,
            "POTIONMASTER" => Role.POTIONMASTER,
            "RITUALIST" => Role.RITUALIST,
            "VOODOOMASTER" => Role.VOODOOMASTER,
            "WILDLING" => Role.WILDLING,
            "WITCH" => Role.WITCH,
            "ARSONIST" => Role.ARSONIST,
            "BAKER" => Role.BAKER,
            "BERSERKER" => Role.BERSERKER,
            "DOOMSAYER" => Role.DOOMSAYER,
            "EXECUTIONER" => Role.EXECUTIONER,
            "JESTER" => Role.JESTER,
            "PIRATE" => Role.PIRATE,
            "PLAGUEBEARER" => Role.PLAGUEBEARER,
            "SERIALKILLER" => Role.SERIALKILLER,
            "SHROUD" => Role.SHROUD,
            "SOULCOLLECTOR" => Role.SOULCOLLECTOR,
            "WEREWOLF" => Role.WEREWOLF,
            "FAMINE" => Role.FAMINE,
            "WAR" => Role.WAR,
            "PESTILENCE" => Role.PESTILENCE,
            "DEATH" => Role.DEATH,
            "CURSEDSOUL" => Role.CURSED_SOUL,
            "VAMPIRE" => Role.VAMPIRE,
            "PILGRIM" => Role.PILGRIM,
            "COVENITE" => Role.COVENITE,
            "CATALYST" => Role.CATALYST,
            "CULTIST" => Role.CULTIST,
            _ => Role.NONE,
        };

    private static Role BtosNameToRole(string name) =>
        name switch
        {
            "ADMIRER" => RolePlus.ADMIRER,
            "AMNESIAC" => RolePlus.AMNESIAC,
            "BODYGUARD" => RolePlus.BODYGUARD,
            "CLERIC" => RolePlus.CLERIC,
            "CORONER" => RolePlus.CORONER,
            "CRUSADER" => RolePlus.CRUSADER,
            "DEPUTY" => RolePlus.DEPUTY,
            "INVESTIGATOR" => RolePlus.INVESTIGATOR,
            "JAILOR" => RolePlus.JAILOR,
            "LOOKOUT" => RolePlus.LOOKOUT,
            "MAYOR" => RolePlus.MAYOR,
            "MONARCH" => RolePlus.MONARCH,
            "PROSECUTOR" => RolePlus.PROSECUTOR,
            "PSYCHIC" => RolePlus.PSYCHIC,
            "RETRIBUTIONIST" => RolePlus.RETRIBUTIONIST,
            "SEER" => RolePlus.SEER,
            "SHERIFF" => RolePlus.SHERIFF,
            "SPY" => RolePlus.SPY,
            "TAVERNKEEPER," => RolePlus.TAVERN_KEEPER,
            "TRACKER" => RolePlus.TRACKER,
            "TRAPPER" => RolePlus.TRAPPER,
            "TRICKSTER" => RolePlus.TRICKSTER,
            "VETERAN" => RolePlus.VETERAN,
            "VIGILANTE" => RolePlus.VIGILANTE,
            "CONJURER" => RolePlus.CONJURER,
            "ARCHMAGE" => RolePlus.COVEN_LEADER,
            "DREAMWEAVER" => RolePlus.DREAMWEAVER,
            "ENCHANTER" => RolePlus.ENCHANTER,
            "HEXMASTER" => RolePlus.HEX_MASTER,
            "ILLUSIONIST" => RolePlus.ILLUSIONIST,
            "JINX" => RolePlus.JINX,
            "MEDUSA" => RolePlus.MEDUSA,
            "NECROMANCER" => RolePlus.NECROMANCER,
            "POISONER" => RolePlus.POISONER,
            "POTIONMASTER" => RolePlus.POTION_MASTER,
            "RITUALIST" => RolePlus.RITUALIST,
            "VOODOOMASTER" => RolePlus.VOODOO_MASTER,
            "WILDLING" => RolePlus.WILDLING,
            "WITCH" => RolePlus.WITCH,
            "ARSONIST" => RolePlus.ARSONIST,
            "BAKER" => RolePlus.BAKER,
            "BERSERKER" => RolePlus.BERSERKER,
            "DOOMSAYER" => RolePlus.DOOMSAYER,
            "EXECUTIONER" => RolePlus.EXECUTIONER,
            "JESTER" => RolePlus.JESTER,
            "PIRATE" => RolePlus.PIRATE,
            "PLAGUEBEARER" => RolePlus.PLAGUEBEARER,
            "SERIALKILLER" => RolePlus.SERIAL_KILLER,
            "SHROUD" => RolePlus.SHROUD,
            "SOULCOLLECTOR" => RolePlus.SOUL_COLLECTOR,
            "WEREWOLF" => RolePlus.WEREWOLF,
            "FAMINE" => RolePlus.FAMINE,
            "WAR" => RolePlus.WAR,
            "PESTILENCE," => RolePlus.PESTILENCE,
            "DEATH" => RolePlus.DEATH,
            "CURSEDSOUL" => RolePlus.CURSED_SOUL,
            "JACKAL" => RolePlus.JACKAL,
            "MARSHAL" => RolePlus.MARSHAL,
            "JUDGE" => RolePlus.JUDGE,
            "AUDITOR" => RolePlus.AUDITOR,
            "INQUISITOR" => RolePlus.INQUISITOR,
            "STARSPAWN" => RolePlus.STARSPAWN,
            "ORACLE" => RolePlus.ORACLE,
            "WARLOCK" => RolePlus.WARLOCK,
            "VAMPIRE" => RolePlus.VAMPIRE,
            "CATALYST" => RolePlus.CATALYST,
            "CULTIST" => RolePlus.CULTIST,
            "SOCIALITE" => RolePlus.SOCIALITE,
            "PACIFIST" => RolePlus.PACIFIST,
            _ => Role.NONE,
        };

    private static Role VanillaShortNameToRole(string name) =>
        name switch
        {
            "ADMI" => Role.ADMIRER,
            "AMNE" => Role.AMNESIAC,
            "BG" => Role.BODYGUARD,
            "CLER" => Role.CLERIC,
            "CORO" => Role.CORONER,
            "CRUS" => Role.CRUSADER,
            "DEP" => Role.DEPUTY,
            "INVEST" => Role.INVESTIGATOR,
            "JAIL" => Role.JAILOR,
            "LO" => Role.LOOKOUT,
            "MARSH" => Role.MARSHAL,
            "MON" => Role.MONARCH,
            "ORAC" => Role.ORACLE,
            "PROS" => Role.PROSECUTOR,
            "PSY" => Role.PSYCHIC,
            "RET" => Role.RETRIBUTIONIST,
            "RETRI" => Role.RETRIBUTIONIST,
            "SHER" => Role.SHERIFF,
            "SOCIALITE" => Role.SOCIALITE,
            "SOCIAL" => Role.SOCIALITE,
            "SOC" => Role.SOCIALITE,
            "TAVERN" => Role.TAVERNKEEPER,
            "TAV" => Role.TAVERNKEEPER,
            "TRACK" => Role.TRACKER,
            "TRAP" => Role.TRAPPER,
            "TRICK" => Role.TRICKSTER,
            "VET" => Role.VETERAN,
            "VIGI" => Role.VIGILANTE,
            "VIG" => Role.VIGILANTE,
            "CONJ" => Role.CONJURER,
            "ARCH" => Role.COVENLEADER,
            "AM" => Role.COVENLEADER,
            "CL" => Role.COVENLEADER,
            "DREAM" => Role.DREAMWEAVER,
            "DW" => Role.DREAMWEAVER,
            "ENCH" => Role.ENCHANTER,
            "HM" => Role.HEXMASTER,
            "HEX" => Role.HEXMASTER,
            "ILLU" => Role.ILLUSIONIST,
            "MED" => Role.MEDUSA,
            "DUSA" => Role.MEDUSA,
            "NECRO" => Role.NECROMANCER,
            "POIS" => Role.POISONER,
            "PM" => Role.POTIONMASTER,
            "RIT" => Role.RITUALIST,
            "VOODOO" => Role.VOODOOMASTER,
            "VM" => Role.VOODOOMASTER,
            "WILD" => Role.WILDLING,
            "ARSO" => Role.ARSONIST,
            "BERS" => Role.BERSERKER,
            "DOOM" => Role.DOOMSAYER,
            "EXE" => Role.EXECUTIONER,
            "JEST" => Role.JESTER,
            "RAT" => Role.PIRATE,
            "PLAGUE" => Role.PLAGUEBEARER,
            "PB" => Role.PLAGUEBEARER,
            "SK" => Role.SERIALKILLER,
            "SC" => Role.SOULCOLLECTOR,
            "WW" => Role.WEREWOLF,
            "PEST" => Role.PESTILENCE,
            "CS" => Role.CURSED_SOUL,
            "VAMP" => Role.VAMPIRE,
            "PIL" => Role.PILGRIM,
            "CATA" => Role.CATALYST,
            "CAT" => Role.CATALYST,
            "CULT" => Role.CULTIST,
            _ => Role.NONE,
        };

    private static Role BtosShortNameToRole(string name) =>
        name switch
        {
            "ADMI" => RolePlus.ADMIRER,
            "AMNE" => RolePlus.AMNESIAC,
            "BG" => RolePlus.BODYGUARD,
            "CLER" => RolePlus.CLERIC,
            "CORO" => RolePlus.CORONER,
            "CRUS" => RolePlus.CRUSADER,
            "DEP" => RolePlus.DEPUTY,
            "INVEST" => RolePlus.INVESTIGATOR,
            "JAIL" => RolePlus.JAILOR,
            "LO" => RolePlus.LOOKOUT,
            "MON" => RolePlus.MONARCH,
            "PROS" => RolePlus.PROSECUTOR,
            "PSY" => RolePlus.PSYCHIC,
            "RETRI" => RolePlus.RETRIBUTIONIST,
            "RET" => RolePlus.RETRIBUTIONIST,
            "SHER" => RolePlus.SHERIFF,
            "TAV" => RolePlus.TAVERN_KEEPER,
            "TRACK" => RolePlus.TRACKER,
            "TRAP" => RolePlus.TRAPPER,
            "TRICK" => RolePlus.TRICKSTER,
            "VET" => RolePlus.VETERAN,
            "VIGI" => RolePlus.VIGILANTE,
            "VIG" => RolePlus.VIGILANTE,
            "CONJ" => RolePlus.CONJURER,
            "ARCH" => RolePlus.COVEN_LEADER,
            "AM" => RolePlus.COVEN_LEADER,
            "CL" => RolePlus.COVEN_LEADER,
            "DW" => RolePlus.DREAMWEAVER,
            "ENCH" => RolePlus.ENCHANTER,
            "HM" => RolePlus.HEX_MASTER,
            "ILLU" => RolePlus.ILLUSIONIST,
            "DUSA" => RolePlus.MEDUSA,
            "NECRO" => RolePlus.NECROMANCER,
            "NEC" => RolePlus.NECROMANCER,
            "POIS" => RolePlus.POISONER,
            "PM" => RolePlus.POTION_MASTER,
            "RIT" => RolePlus.RITUALIST,
            "VM" => RolePlus.VOODOO_MASTER,
            "VOODOO" => RolePlus.VOODOO_MASTER,
            "WILD" => RolePlus.WILDLING,
            "ARSO" => RolePlus.ARSONIST,
            "BERS" => RolePlus.BERSERKER,
            "DOOM" => RolePlus.DOOMSAYER,
            "EXE" => RolePlus.EXECUTIONER,
            "JEST" => RolePlus.JESTER,
            "RAT" => RolePlus.PIRATE,
            "PB" => RolePlus.PLAGUEBEARER,
            "SK" => RolePlus.SERIAL_KILLER,
            "SC" => RolePlus.SOUL_COLLECTOR,
            "WW" => RolePlus.WEREWOLF,
            "PEST" => RolePlus.PESTILENCE,
            "DEATH" => RolePlus.DEATH,
            "CS" => RolePlus.CURSED_SOUL,
            "JACK" => RolePlus.JACKAL,
            "MARSH" => RolePlus.MARSHAL,
            "ADUI" => RolePlus.AUDITOR,
            "INQUIS" => RolePlus.INQUISITOR,
            "INQ" => RolePlus.INQUISITOR,
            "SS" => RolePlus.STARSPAWN,
            "ORAC" => RolePlus.ORACLE,
            "WL" => RolePlus.WARLOCK,
            "VAMP" => RolePlus.VAMPIRE,
            "CATA" => RolePlus.CATALYST,
            "CAT" => RolePlus.CATALYST,
            "CULT" => RolePlus.CULTIST,
            "SOCI" => RolePlus.SOCIALITE,
            "SOC" => RolePlus.SOCIALITE,
            "PACI" => RolePlus.PACIFIST,
            "PAC" => RolePlus.PACIFIST,
            _ => Role.NONE,
        };

    private static FactionType VanillaNameToFaction(string name) =>
        name switch
        {
            "TOWN" => FactionType.TOWN,
            "COVEN" => FactionType.COVEN,
            "SERIALKILLER" => FactionType.SERIALKILLER,
            "ARSONIST" => FactionType.ARSONIST,
            "WEREWOLF" => FactionType.WEREWOLF,
            "SHROUD" => FactionType.SHROUD,
            "APOCALYPSE" => FactionType.APOCALYPSE,
            "EXECUTIONER" => FactionType.EXECUTIONER,
            "JESTER" => FactionType.JESTER,
            "PIRATE" => FactionType.PIRATE,
            "DOOMSAYER" => FactionType.DOOMSAYER,
            "VAMPIRE" => FactionType.VAMPIRE,
            "CURSEDSOUL" => FactionType.CURSED_SOUL,
            _ => FactionType.NONE,
        };

    private static FactionType BtosNameToFaction(string name) =>
        name switch
        {
            "TOWN" => FactionTypePlus.TOWN,
            "COVEN" => FactionTypePlus.COVEN,
            "SERIALKILLER" => FactionTypePlus.SERIALKILLER,
            "ARSONIST" => FactionTypePlus.ARSONIST,
            "WEREWOLF" => FactionTypePlus.WEREWOLF,
            "SHROUD" => FactionTypePlus.SHROUD,
            "APOCALYPSE" => FactionTypePlus.APOCALYPSE,
            "EXECUTIONER" => FactionTypePlus.EXECUTIONER,
            "JESTER" => FactionTypePlus.JESTER,
            "PIRATE" => FactionTypePlus.PIRATE,
            "DOOMSAYER" => FactionTypePlus.DOOMSAYER,
            "VAMPIRE" => FactionTypePlus.VAMPIRE,
            "CURSEDSOUL" => FactionTypePlus.CURSEDSOUL,
            "JACKAL" => FactionTypePlus.JACKAL,
            "FROGS" => FactionTypePlus.FROGS,
            "LIONS" => FactionTypePlus.LIONS,
            "HAWKS" => FactionTypePlus.HAWKS,
            "JUDGE" => FactionTypePlus.JUDGE,
            "AUDITOR" => FactionTypePlus.AUDITOR,
            "STARSPAWN" => FactionTypePlus.STARSPAWN,
            "INQUISITOR" => FactionTypePlus.INQUISITOR,
            "EGOTIST" => FactionTypePlus.EGOTIST,
            "PANDORA" => FactionTypePlus.PANDORA,
            "COMPLIANCE" => FactionTypePlus.COMPLIANCE,
            "LOVERS" => FactionTypePlus.LOVERS,
            _ => FactionType.NONE,
        };

    private static FactionType VanillaShortNameToFaction(string name) =>
        name switch
        {
            "T" => FactionType.TOWN,
            "C" => FactionType.COVEN,
            "COV" => FactionType.COVEN,
            "SK" => FactionType.SERIALKILLER,
            "ARSO" => FactionType.ARSONIST,
            "WW" => FactionType.WEREWOLF,
            "S" => FactionType.SHROUD,
            "APOC" => FactionType.APOCALYPSE,
            "A" => FactionType.APOCALYPSE,
            "EXE" => FactionType.EXECUTIONER,
            "JEST" => FactionType.JESTER,
            "RAT" => FactionType.PIRATE,
            "DOOM" => FactionType.DOOMSAYER,
            "VAMP" => FactionType.VAMPIRE,
            "V" => FactionType.VAMPIRE,
            "CS" => FactionType.CURSED_SOUL,
            _ => FactionType.NONE,
        };

    private static FactionType BtosShortNameToFaction(string name) =>
        name switch
        {
            "T" => FactionTypePlus.TOWN,
            "C" => FactionTypePlus.COVEN,
            "COV" => FactionTypePlus.COVEN,
            "SK" => FactionTypePlus.SERIALKILLER,
            "ARSO" => FactionTypePlus.ARSONIST,
            "WW" => FactionTypePlus.WEREWOLF,
            "APOC" => FactionTypePlus.APOCALYPSE,
            "A" => FactionTypePlus.APOCALYPSE,
            "EXE" => FactionTypePlus.EXECUTIONER,
            "JEST" => FactionTypePlus.JESTER,
            "RAT" => FactionTypePlus.PIRATE,
            "DOOM" => FactionTypePlus.DOOMSAYER,
            "VAMP" => FactionTypePlus.VAMPIRE,
            "V" => FactionTypePlus.VAMPIRE,
            "CS" => FactionTypePlus.CURSEDSOUL,
            "JACK" => FactionTypePlus.JACKAL,
            "J" => FactionTypePlus.JACKAL,
            "FROG" => FactionTypePlus.FROGS,
            "LION" => FactionTypePlus.LIONS,
            "HAWK" => FactionTypePlus.HAWKS,
            "JUDGE" => FactionTypePlus.JUDGE,
            "EGO" => FactionTypePlus.EGOTIST,
            "E" => FactionTypePlus.EGOTIST,
            "PAND" => FactionTypePlus.PANDORA,
            "P" => FactionTypePlus.PANDORA,
            "COMP" => FactionTypePlus.COMPLIANCE,
            _ => FactionType.NONE,
        };

    public static Role NameToRole(string name)
    {
        name = name.Trim().ToUpper().Replace("?", "");
        Role foundRole;
        if (!BTOSInfo.IS_MODDED)
            foundRole = VanillaNameToRole(name);
        else
            foundRole = BtosNameToRole(name);

        if (foundRole != Role.NONE)
            return foundRole;

        if (!BTOSInfo.IS_MODDED)
            foundRole = VanillaShortNameToRole(name);
        else
            foundRole = BtosShortNameToRole(name);

        if (foundRole == Role.NONE)
            Console.WriteLine($"RLO Unable to get role from {name}");
        return foundRole;
    }

    public static FactionType NameToFaction(string name)
    {
        name = name.Trim().ToUpper();
        FactionType foundFaction;
        if (!BTOSInfo.IS_MODDED)
            foundFaction = VanillaNameToFaction(name);
        else
            foundFaction = BtosNameToFaction(name);

        if (foundFaction != FactionType.NONE)
            return foundFaction;

        if (!BTOSInfo.IS_MODDED)
            foundFaction = VanillaShortNameToFaction(name);
        else
            foundFaction = BtosShortNameToFaction(name);

        if (foundFaction == FactionType.NONE)
            Console.WriteLine($"RLO Unable to get faction from {name}");
        return foundFaction;
    }
}
