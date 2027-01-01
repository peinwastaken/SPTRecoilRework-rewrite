using EFT.Animations;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System.Reflection;
using UnityEngine;

namespace RecoilReworkClient.Patches;

public class ProcessEffectorsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ProceduralWeaponAnimation), nameof(ProceduralWeaponAnimation.ProcessEffectors));
    }

    [PatchPrefix]
    private static bool PatchPrefix(
        ProceduralWeaponAnimation __instance,
        float deltaTime,
        int nFixedFrames,
        Vector3 motion,
        Vector3 velocity)
    {
        __instance.MotionReact.Motion = motion;
        __instance.MotionReact.Velocity = velocity;
        __instance._strategy.ProcessEffectors(__instance, deltaTime, nFixedFrames);
        __instance._strategy.ApplyTransformations(__instance, deltaTime, false);
        __instance._strategy.ApplyCameraTransformations(__instance, deltaTime);
        return false;
    }
}
