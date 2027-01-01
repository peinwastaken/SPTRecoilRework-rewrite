using EFT.Animations;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace RecoilReworkClient.Patches
{
    public class ApplyThirdPersonTransformationsPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ThirdPersonStrategy), nameof(ThirdPersonStrategy.ApplyTransformations));
        }

        [PatchPrefix]
        public static bool PatchPrefix(ThirdPersonStrategy __instance, ProceduralWeaponAnimation pwa, float dt)
        {
            pwa.ZeroAdjustments();
            pwa.UpdateAimWeight(dt);
            pwa.BlendAnimatorPose(dt);
            pwa.ApplyPosition();
            pwa.ApplyComplexRotation(dt);
            pwa.ApplyTacticalReloadTransformations();
            pwa.AvoidObstacles();
            return false;
        } 
    }
}
