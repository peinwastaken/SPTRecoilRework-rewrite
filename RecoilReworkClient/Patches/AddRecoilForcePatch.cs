using EFT;
using EFT.Animations.NewRecoil;
using HarmonyLib;
using RecoilReworkClient.Controllers;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace RecoilReworkClient.Patches
{
    // ShotEffector.Process is inlined into Shoot in 5.0, this is the first real call after it
    public class AddRecoilForcePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(NewRecoilShotEffect), nameof(NewRecoilShotEffect.AddRecoilForce));
        }

        [PatchPrefix]
        private static bool Prefix(NewRecoilShotEffect __instance)
        {
            RecoilController controller = RecoilController.Instance;
            if (!controller) return true;

            Player.FirearmController fc = __instance._firearmController;
            if (!fc) return true;

            Player player = fc.GetComponent<Player>();
            if (!player || !player.IsYourPlayer) return true;
            
            controller.OnShoot();
            
            return false;
        }
    }
}
