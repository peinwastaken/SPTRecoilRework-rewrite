using EFT.InventoryLogic;
using HarmonyLib;
using RecoilReworkClient.Helpers;
using SPT.Reflection.Patching;
using System.Reflection;
using UnityEngine;
using RangeAttribute = GClass3378;

namespace RecoilReworkClient.Patches;

public class WeaponCtorPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.DeclaredConstructor(typeof(Weapon), [
            typeof(string),
            typeof(WeaponTemplate)
        ]);
    }

    [PatchPostfix]
    private static void PatchPostfix(Weapon __instance)
    {
        AttributeHelper.UpdateItemAttribute<RangeAttribute>(__instance, EItemAttributeId.RecoilUp, attribute =>
        {
            attribute.StringValue = () => "67";
            attribute.Range = new Vector2(0f, 250f);
        });
        
        AttributeHelper.UpdateItemAttribute<RangeAttribute>(__instance, EItemAttributeId.RecoilBack, attribute =>
        {
            attribute.StringValue = () => "67";
            attribute.Range = new Vector2(0f, 250f);
        });
    }
}
