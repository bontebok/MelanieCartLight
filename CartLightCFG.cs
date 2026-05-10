using BepInEx.Configuration;

namespace MelanieCartLight
{
  internal static class CartLightCFG
  {
    internal static ConfigEntry<int>? range;
    internal static ConfigEntry<int>? bright;
    internal static ConfigEntry<string>? color;
    internal static ConfigEntry<bool>? shopOff;

    internal static void SetupConfig(ConfigFile config)
    {
      range = config.Bind("Light Settings", "Range", 20, "Adjust the range of cart lights.");
      bright = config.Bind("Light Settings", "Brightness", 3, "Adjust the brightness of cart lights.");
      color = config.Bind("Light Settings", "Light Color", "#FFF888", "Adjust the color of cart lights.");
      shopOff = config.Bind("Light Settings", "Turn Off Lights in Shop", false, "Toggle turning off cart lights when in shop.");
    }
  }
}