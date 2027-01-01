using EFT;
using EFT.Animations;
using HarmonyLib;
using RecoilReworkClient.Controllers;
using SPTushonka.Reflection.Patching;
using System;
using System.Reflection;

namespace RecoilReworkClient.Patches;

public class InitTransformsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ProceduralWeaponAnimation), nameof(ProceduralWeaponAnimation.InitTransforms));
    }

    [PatchPostfix]
    private static void PatchPostfix(ProceduralWeaponAnimation __instance)
    {
        try
        {
            Player.FirearmController firearmController = __instance._firearmController;
            if (firearmController == null) return;
            
            RecoilController controller = firearmController.GetComponent<RecoilController>();
            if (controller == null) return;
            
            controller.InitBarrel(__instance);
        }
        catch (Exception e)
        {
            Plugin.Logger.LogError(e);
            throw;
        }
    }
}
