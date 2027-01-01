using EFT.InventoryLogic;
using HarmonyLib;
using RecoilReworkClient.Helpers;
using SPTushonka.Reflection.Patching;
using System;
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
        // the weapon owns these delegates. a strong capture from our side would keep every gun ever made in memory
        var weaponRef = new Il2CppSystem.WeakReference(weapon);

        AttributeHelper.UpdateItemAttribute<RangedItemAttribute>(weapon, attributeId, attribute =>
        {
            // the bar draws base + base * delta
            attribute.Base = new Func<float>(() => GetBareStat(weaponRef, axis));
            attribute.Delta = new Func<float>(() =>
            {
                float bare = GetBareStat(weaponRef, axis);
                return bare > 0f ? GetStat(weaponRef, axis) / bare - 1f : 0f;
            });
            attribute.StringValue = new Func<string>(() => Mathf.RoundToInt(GetStat(weaponRef, axis)).ToString());
            attribute.Range = new Vector2(0f, 500f);
        });
    }

    private static float GetStat(Il2CppSystem.WeakReference weaponRef, int axis)
    {
        Weapon weapon = weaponRef.Target?.TryCast<Weapon>();
        return weapon == null ? 0f : RecoilCalculator.GetStatRecoil(weapon)[axis];
    }

    private static float GetBareStat(Il2CppSystem.WeakReference weaponRef, int axis)
    {
        Weapon weapon = weaponRef.Target?.TryCast<Weapon>();
        return weapon == null ? 0f : RecoilCalculator.GetBareStatRecoil(weapon)[axis];
    }
}
