using HarmonyLib;
using UnityEngine;

namespace MelanieCartLight
{
  public class CartLightPatch
  {
    [HarmonyPostfix]
    [HarmonyPatch(typeof(PhysGrabCart), "Start")]
    private static void StartRPCPatch(PhysGrabCart __instance)
    {
      if (Plugin.bundle == null) return;

      switch (__instance.name)
      {
        case "Item Cart Medium(Clone)":
        case "Item Cart kek_Big(Clone)":
          GameObject light0_1 = Object.Instantiate(Plugin.bundle.LoadAsset<GameObject>("Assets/MelanieCartLight/Prefab/Worklight0.prefab"), Vector3.zero, new Quaternion(0.0f, 0.0f, 0.0f, 0.0f), __instance.transform);
          light0_1.transform.localPosition = new Vector3(0.0f, 0.23f, 0.95f);
          light0_1.transform.localEulerAngles = Vector3.zero;
          LightCFG(light0_1);
          break;
        case "Item Cart Small(Clone)":
        case "Item Cart Small Plus(Clone)":
          GameObject light0_2 = Object.Instantiate(Plugin.bundle.LoadAsset<GameObject>("Assets/MelanieCartLight/Prefab/Worklight0.prefab"), Vector3.zero, new Quaternion(0.0f, 0.0f, 0.0f, 0.0f), __instance.transform);
          light0_2.transform.localPosition = new Vector3(0.0f, 0.32f, 0.39f);
          light0_2.transform.localEulerAngles = Vector3.zero;
          light0_2.transform.localScale = new Vector3(1f, 1f, 0.6f);
          LightCFG(light0_2);
          break;
      }
    }

    private static void LightCFG(GameObject light0)
    {
      ColorUtility.TryParseHtmlString(CartLightCFG.color?.Value, out Color color);
      light0.GetComponent<MeshRenderer>().materials[1].color = color;
      light0.GetComponent<MeshRenderer>().materials[1].SetColor("_EmissionColor", color);

      if (CartLightCFG.shopOff != null && CartLightCFG.shopOff.Value && RunManager.instance.levelShop.Contains(RunManager.instance.levelCurrent))
      {
        light0.GetComponent<Light>().enabled = false;
      }
      else
      {
        light0.GetComponent<Light>().range = (float)(CartLightCFG.range?.Value ?? 20f);
        light0.GetComponent<Light>().intensity = (float)(CartLightCFG.bright?.Value ?? 3f);
        light0.GetComponent<Light>().color = color;
      }
    }
  }
}