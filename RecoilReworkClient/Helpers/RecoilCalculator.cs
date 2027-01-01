using EFT.InventoryLogic;
using RecoilReworkClient.Config.Settings;
using RecoilReworkClient.Models;
using UnityEngine;

namespace RecoilReworkClient.Helpers
{
    // shared by the held weapon and the inspect screen so the stats cant drift from the real recoil
    public static class RecoilCalculator
    {
        // x - vertical, y - horizontal
        public static Vector2 GetKick(Weapon weapon)
        {
            CaliberData caliber = weapon.GetCaliberData();
            RecoilModifierData modifiers = weapon.GetModifierData();
            Vector2 configMult = BaseRecoilSettings.BaseKickMultiplier.Value;

            return new Vector2(
                caliber.BaseVerticalKick * modifiers.VerticalKickMultiplier * configMult.x,
                caliber.BaseHorizontalKick * modifiers.HorizontalKickMultiplier * configMult.y);
        }

        public static float GetBackwardsForce(CaliberData caliber)
        {
            return Mathf.Clamp(caliber.BaseBackwardsRecoil, 0f, 4f);
        }

        public static float GetWeightAngleMult(float weight)
        {
            return 0.2f + 3f * Mathf.Exp(-weight * 0.3f);
        }

        // bullpups get a reduction because they cant equip buffer tubes or stocks
        public static float GetStockAngleMult(bool hasStock, bool isBullpup)
        {
            if (isBullpup) return 0.8f;

            return hasStock ? 1f : 1.3f;
        }

        // x - vertical, y - horizontal
        public static Vector2 GetAngleRecoil(Weapon weapon, float weight, float attachmentReduction)
        {
            Vector2 kick = GetKick(weapon);
            Vector2 angleMult = BaseRecoilSettings.BaseAngleMultiplier.Value;
            Vector2 backwardsModifier = BaseRecoilSettings.BackwardsToAngleRecoilModifier.Value;
            float backwardsSquared = Mathf.Pow(GetBackwardsForce(weapon.GetCaliberData()), 2f);
            float weaponMult = BaseRecoilSettings.WeaponKickToAngleMult.Value
                * Mathf.Clamp01(1f + attachmentReduction)
                * GetWeightAngleMult(weight);

            return new Vector2(
                kick.x * angleMult.x * (1f + backwardsModifier.x * backwardsSquared),
                kick.y * angleMult.y * (1f + backwardsModifier.y * backwardsSquared)) * weaponMult;
        }

        // recoil per shot as built, before ammo and stance
        public static Vector2 GetStatRecoil(Weapon weapon)
        {
            return GetAngleRecoil(weapon, weapon.TotalWeight, weapon.GetAttachmentRecoilReduction())
                * GetStockAngleMult(weapon.HasStock(), weapon.IsBullpup());
        }

        // same gun with nothing attached. only depends on the template, otherwise comparing two builds shows two diffs
        public static Vector2 GetBareStatRecoil(Weapon weapon)
        {
            return GetAngleRecoil(weapon, weapon.Template.Weight, 0f)
                * GetStockAngleMult(false, weapon.IsBullpup());
        }
    }
}
