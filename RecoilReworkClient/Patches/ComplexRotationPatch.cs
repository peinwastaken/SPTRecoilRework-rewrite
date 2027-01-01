using EFT;
using EFT.Animations;
using HarmonyLib;
using RecoilReworkClient.Controllers;
using SPTushonka.Reflection.Patching;
using System.Reflection;
using UnityEngine;

namespace RecoilReworkClient.Patches
{
    public class ComplexRotationPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ProceduralWeaponAnimation), nameof(ProceduralWeaponAnimation.ApplyComplexRotation));
        }

        [PatchPrefix]
        private static bool Prefix(ProceduralWeaponAnimation __instance)
        {
            Player.FirearmController firearmController = __instance.Shootingg._firearmController;
            if (firearmController == null) return true;

            Player player = firearmController.GetComponent<Player>();
            if (player == null) return true;

            if (player.IsYourPlayer)
            {
                RecoilController.Instance?.ApplyComplexRotation(__instance);
            }

            LeftStanceStateController leftStanceController = player.GetComponent<LeftStanceStateController>();

            if (leftStanceController != null)
            {
                leftStanceController.ApplyComplexRotation(player.ProceduralWeaponAnimation);
            }
            
            return false;
        }
    }
}
