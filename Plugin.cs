using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace MelanieCartLight
{
  [BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
  public class Plugin : BaseUnityPlugin
  {
    internal static Plugin Instance { get; private set; } = null!;
    private readonly Harmony harmony = new Harmony(PluginInfo.PLUGIN_NAME);
    private static ManualLogSource? logger;
    public static AssetBundle? bundle;

    private void Awake()
    {
      Instance = this;
      CartLightCFG.SetupConfig(Config);
      logger = BepInEx.Logging.Logger.CreateLogSource(PluginInfo.PLUGIN_NAME);
      harmony.PatchAll(typeof(CartLightPatch));
      bundle = AssetBundle.LoadFromFile(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "melaniecartlight"));
    }
  }
}