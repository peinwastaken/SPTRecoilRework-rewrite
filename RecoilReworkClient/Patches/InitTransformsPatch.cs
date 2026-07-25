using EFT;
using EFT.Animations;
using HarmonyLib;
using RecoilReworkClient.Controllers;
using RootMotion.FinalIK;
using SPT.Reflection.Patching;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace RecoilReworkClient.Patches;

public class InitTransformsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ProceduralWeaponAnimation), nameof(ProceduralWeaponAnimation.InitTransforms));
    }

    [PatchPostfix]
    private static void PatchPostfix(ProceduralWeaponAnimation __instance, TransformLinks hierarchy, Player.FirearmController ____firearmController)
    {
        try
        {
            if (____firearmController == null) return;
            
            RecoilController controller = ____firearmController.GetComponent<RecoilController>();
            if (controller == null) return;
            
            Transform fireport = __instance.HandsContainer.Fireport;
            Transform modMagazine = TransformHelperClass.FindTransformRecursive(hierarchy.transform, "mod_magazine");
            if (modMagazine == null) return;
            
            // temu barrel length
            Vector3 offset = fireport.position - modMagazine.position;
            float forwardLength = Mathf.Abs(Vector3.Dot(offset, modMagazine.forward));
            float rightLength = Mathf.Abs(Vector3.Dot(offset, modMagazine.right));
            float upLength = Mathf.Abs(Vector3.Dot(offset, modMagazine.up));
            float distance = offset.magnitude;
            
            Plugin.Logger.LogInfo("---------");
            Plugin.Logger.LogInfo($"forward: {forwardLength:F2}, right: {rightLength:F2}, up: {upLength:F2}");
            Plugin.Logger.LogInfo($"distance: {distance}");
            
            controller.SetBarrelLength(distance);
        }
        catch (Exception e)
        {
            Plugin.Logger.LogError(e);
            throw;
        }
    }
}
