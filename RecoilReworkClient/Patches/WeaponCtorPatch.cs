using EFT.InventoryLogic;
using HarmonyLib;
using RecoilReworkClient.Helpers;
using SPT.Reflection.Patching;
using System.Reflection;
using UnityEngine;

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
        // server data never arrived, leave the vanilla stats alone
        if (Plugin.CaliberData == null || Plugin.RecoilModifierData == null) return;

        SetRecoilStat(__instance, EItemAttributeId.RecoilUp, 0);
        SetRecoilStat(__instance, EItemAttributeId.RecoilBack, 1);
    }

    private static void SetRecoilStat(Weapon weapon, EItemAttributeId attributeId, int axis)
    {
        AttributeHelper.UpdateItemAttribute<RangedItemAttribute>(weapon, attributeId, attribute =>
        {
            // the bar draws base + base * delta
            attribute.Base = () => RecoilCalculator.GetBareStatRecoil(weapon)[axis];
            attribute.Delta = () =>
            {
                float bare = RecoilCalculator.GetBareStatRecoil(weapon)[axis];
                return bare > 0f ? RecoilCalculator.GetStatRecoil(weapon)[axis] / bare - 1f : 0f;
            };
            attribute.StringValue = () => Mathf.RoundToInt(RecoilCalculator.GetStatRecoil(weapon)[axis]).ToString();
            attribute.Range = new Vector2(0f, 500f);
        });
    }
}
