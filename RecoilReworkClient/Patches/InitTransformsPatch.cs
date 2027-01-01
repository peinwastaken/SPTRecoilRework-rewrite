using EFT;
using EFT.Animations;
using HarmonyLib;
using RecoilReworkClient.Controllers;
using SPT.Reflection.Patching;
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
    private static void PatchPostfix(ProceduralWeaponAnimation __instance, Player.FirearmController ____firearmController)
    {
        try
        {
            if (____firearmController == null) return;
            
            RecoilController controller = ____firearmController.GetComponent<RecoilController>();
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
