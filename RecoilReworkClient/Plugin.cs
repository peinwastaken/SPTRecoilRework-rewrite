using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using RecoilReworkClient.Config;
using RecoilReworkClient.Config.Settings;
using RecoilReworkClient.Helpers;
using RecoilReworkClient.Models;
using RecoilReworkClient.Patches;
using System;
using System.Collections.Generic;

namespace RecoilReworkClient
{
    [BepInPlugin("com.pein.recoilrework2", "Recoil Rework Rewrite", "2.0.0")]
    [BepInDependency("com.sptushonka.core")]
    public class Plugin : BasePlugin
    {
        internal static ManualLogSource Logger;

        public static Dictionary<string, CaliberData> CaliberData;
        public static Dictionary<string, RecoilModifierData> RecoilModifierData;

        public override void Load()
        {
            Logger = Log;

            try
            {
                EnablePatches();
                FetchData();
                BindConfigs();
            
                Logger.LogInfo($"Loaded Recoil Rework {MetadataHelper.GetMetadata(this).Version}!");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                throw;
            }
        }

        private void EnablePatches()
        {
            new ComplexRotationPatch().Enable();
            new RecalculateRecoilParamsPatch().Enable();
            new AddRecoilForcePatch().Enable();
            new PlayerInitPatch().Enable();
            new LerpCameraPatch().Enable();
            new MovementContextToggleStancePatch().Enable();
            new FirearmControllerChangeStancePatch().Enable();
            new MovementContextSetLeftStancePatch().Enable();
            new MountedWeaponCameraPatch().Enable();
            new InitTransformsPatch().Enable();
            new WeaponCtorPatch().Enable();
            // new ProcessEffectorsPatch().Enable();
            // new DisableLeftStanceFromBodyPatch().Enable();
            // new DisableLeftStanceFromHandsPatch().Enable();
            // new DisableLeftStanceFromInventoryPatch().Enable();
            //new ApplyThirdPersonTransformationsPatch().Enable();
        }

        private void BindConfigs()
        {
            DebugSettings.Bind(0, Category.Debug, Config);
            GeneralSettings.Bind(1, Category.General, Config);
            BaseRecoilSettings.Bind(2, Category.RecoilParameters, Config);
            OnShotSettings.Bind(3, Category.ShotBehavior, Config);
            SprayPenaltySettings.Bind(4, Category.SprayPenalty, Config);
            StanceSettings.Bind(5, Category.Stance, Config);
            CameraRecoilSettings.Bind(6, Category.CameraRecoil, Config);
        }

        private void FetchData()
        {
            CaliberData = RouteHelper.FetchCaliberData();
            RecoilModifierData = RouteHelper.FetchModifierData();
            
            Logger.LogInfo($"Caliber data count: {CaliberData.Count}");
            foreach (var caliber in CaliberData)
            {
                Logger.LogInfo(caliber.Key);
            }
            
            Logger.LogInfo($"Recoil modifier data count: {RecoilModifierData.Count}");
        }
    }
}
