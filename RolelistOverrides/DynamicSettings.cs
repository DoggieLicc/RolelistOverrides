using SML;

namespace RolelistOverrides;

[DynamicSettings]
public class RolelistOverridesDynamicSettings
{
    public ModSettings.CheckboxSetting TeamFactionOverrides
    {
        get
        {
            ModSettings.CheckboxSetting checkboxSetting = new()
            {
                Name = "[BTOS2] Teams: Override Teams Factions",
                Description =
                    "If enabled, automatic overrides will also override the team faction in the rolelist. (So if a Hawks-Deputy dies, a suitable slot will be Hawks-colored)",
                DefaultValue = true,
                AvailableInGame = true,
                Available = RolelistOverrides.IsBetterTosEnabled(),
            };
            return checkboxSetting;
        }
    }
}
