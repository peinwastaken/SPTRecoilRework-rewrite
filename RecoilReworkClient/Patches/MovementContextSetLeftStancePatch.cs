using EFT;
using HarmonyLib;
using RecoilReworkClient.Controllers;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace RecoilReworkClient.Patches
{
    public class MovementContextSetLeftStancePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(MovementContext), nameof(MovementContext.SetAnimatorLeftStanceInOneFrame));
        }

        [PatchPrefix]
        private static bool PatchPrefix(MovementContext __instance)
        {
            Player player = __instance._player;
            if (player == null) return true;
            
            LeftStanceStateController controller = player.GetComponent<LeftStanceStateController>();
            if (controller == null) return true;

            return false;
        }
    }
}
