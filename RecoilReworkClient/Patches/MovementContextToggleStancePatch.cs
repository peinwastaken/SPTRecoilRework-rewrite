using EFT;
using HarmonyLib;
using RecoilReworkClient.Controllers;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace RecoilReworkClient.Patches
{
    public class MovementContextToggleStancePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(MovementContext), nameof(MovementContext.SetAnimatorLeftStance));
        }

        [PatchPrefix]
        private static bool PatchPrefix(MovementContext __instance, bool enable)
        {
            Player player = __instance._player;

            if (player.UsedSimplifiedSkeleton)
            {
                return false;
            }
            
            LeftStanceStateController stateController = player.GetComponent<LeftStanceStateController>();

            if (stateController != null)
            {
                stateController.SetLeftStance(enable);
                player.ProceduralWeaponAnimation.LeftStance = enable;
            }
            else
            {
                return true;
            }
            
            return false;
        }
    }
}
