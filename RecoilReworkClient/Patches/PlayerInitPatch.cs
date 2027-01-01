using EFT;
using HarmonyLib;
using RecoilReworkClient.Controllers;
using RecoilReworkClient.Controllers.Debug;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace RecoilReworkClient.Patches
{
    public class PlayerInitPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(Player), nameof(Player.Init));
        }

        [PatchPostfix]
        private static void PatchPostfix(Player __instance)
        {
            if (__instance.IsYourPlayer)
            {
                __instance.gameObject.AddComponent<LeftStanceStateController>();
                __instance.gameObject.AddComponent<RecoilController>();
                __instance.gameObject.AddComponent<RecoilControllerDebugOverlay>();
            }
        }
    }
}
