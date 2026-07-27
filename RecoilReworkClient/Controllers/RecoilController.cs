using EFT;
using EFT.Animations;
using EFT.InventoryLogic;
using HarmonyLib;
using RecoilReworkClient.Config.Settings;
using RecoilReworkClient.Helpers;
using RecoilReworkClient.Models;
using RecoilReworkClient.Physics;
using System;
using System.Reflection;
using UnityEngine;
using Random = UnityEngine.Random;
using Spring = RecoilReworkClient.Physics.Spring;

namespace RecoilReworkClient.Controllers
{
    public class RecoilController : MonoBehaviour
    {
        public static RecoilController Instance;
        
        public Player Player;
        public Weapon CurrentWeapon;
        public CaliberData CurrentCaliberData;
        public ProceduralWeaponAnimation ProceduralWeaponAnimation;
        public LeftStanceStateController LeftStanceController;
        
        public Spring WeaponKickSpring;
        public Spring WeaponPositionSpring;
        public Spring WeaponAngleSpring;
        public Spring CameraRecoilSpring;
        public SmoothNoise WeaponNoiseAngle;
        public SmoothNoise WeaponRollNoiseAngle;

        public Spring CameraPositionSpring;
        public Spring CameraAngleSpring;

        public bool EnableCameraAngleFollow = true;
        public float CameraAngleFollowPitchMultiplier = 1f;
        public float CameraAngleFollowYawMultiplier = -1f;
        
        public float recoilPosInverseMult = 0.02f;
        public float recoilBackPosCamVertOffsetMult = 1f;

        public float KickPitchForce = 70f;
        public float KickYawForce = 30f;
        public float KickRollForce = 200f;

        public float PositionBackwardsForce = 2f;
        public float PositionUpwardsForce = 1f;
        public float PositionSidewaysForce = 0f;
        
        public float AnglePitchForce = 20f;
        public float AngleYawForce = 10f;
        public float AngleRollForce = 0f;
        
        public float AngleSprayPenalty = 0f;
        public float AngleRecoverySpeed = 8f;

        public float AutoCompensationAmount = 0f;
        public float MaxAutoCompensationAmount = 0.5f;
        public float AutoCompensationRecoverySpeed = 8f;
        public Weapon.EFireMode[] AutoCompensationFireModes =
        [
            Weapon.EFireMode.burst,
            Weapon.EFireMode.fullauto
        ];
        
        public float PenaltyRecoveryDelayAfterShot = 0.2f;
        public float AutoCompensationDelayAfterShot = 0.2f;

        public float BarrelLength;
        public float BarrelLengthKickMult;

        public float WeaponWeight;
        public float WeaponWeightAngleMult;
        public float WeaponWeightKickMult;

        public float AttachmentRecoilReduction;
        
        /*
         * x - cam pos right
         * y - cam pos up
         * z - cam pos forward
         */
        public Vector3 camPos = new Vector3(0, 0, 0);
        
        /*
         * x - cam ang pitch
         * y - cam ang yaw
         * z - cam ang roll
         */
        public Vector3 camAng = new Vector3(0, 0, 60);

        private Vector3 _tempPos = Vector3.zero;
        private Quaternion _tempRot = Quaternion.identity;
        private Quaternion _localRot = Quaternion.identity;
        private Quaternion _scopeRot = Quaternion.identity;
        private float _timeSinceLastShot = 0f;
        private float _sprayPenaltyPitchModifier = 1f;
        private float _sprayPenaltyYawModifier = 1f;
        private float _maxWeaponRollNoiseAng = 3f;
        private float _maxWeaponWeight = 15f;

        private FieldInfo _adjustCollimatorsToTrajectoryField;
        private FieldInfo _hasPairOfIronsTransformsField;
        private FieldInfo _currentLosDeltaAngleField;
        private FieldInfo _losDeltaAngleField;
        private FieldInfo _targetScopeRotationField;
        private FieldInfo _displacementStrField;
        
        public bool IsPistol = false;
        public bool HasStock = false;
        public bool IsBullpup = false;

        private Texture2D _debugOverlayBg;

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(this);
                return;
            }

            _adjustCollimatorsToTrajectoryField = AccessTools.Field(typeof(ProceduralWeaponAnimation), "_adjustCollimatorsToTrajectory");
            _hasPairOfIronsTransformsField = AccessTools.Field(typeof(ProceduralWeaponAnimation), "_hasPairOfIronSightTransforms");
            _currentLosDeltaAngleField = AccessTools.Field(typeof(ProceduralWeaponAnimation), "_currentLineOfSightDeltaAngle");
            _losDeltaAngleField = AccessTools.Field(typeof(ProceduralWeaponAnimation), "_lineOfSightDeltaAngle");
            _targetScopeRotationField = AccessTools.Field(typeof(ProceduralWeaponAnimation), "_targetScopeRotation");
            _displacementStrField = AccessTools.Field(typeof(ProceduralWeaponAnimation), "_displacementStr");

            Instance = this;
            Player = GetComponent<Player>();
            LeftStanceController = GetComponent<LeftStanceStateController>();
            ProceduralWeaponAnimation = Player.ProceduralWeaponAnimation;
            
            WeaponKickSpring = new Spring();
            WeaponPositionSpring = new Spring();
            WeaponAngleSpring = new Spring();
            WeaponNoiseAngle = new SmoothNoise();
            WeaponRollNoiseAngle = new SmoothNoise();
            
            CameraPositionSpring = new Spring();
            CameraAngleSpring = new Spring();
            CameraRecoilSpring = new Spring();

            WeaponKickSpring.DampingRatio = 0.4f;
            WeaponKickSpring.Frequency = 5f;
            WeaponKickSpring.Mass = 1f;
            WeaponKickSpring.Speed = 1f;

            WeaponPositionSpring.DampingRatio = 1f;
            WeaponPositionSpring.Frequency = 5f;
            WeaponPositionSpring.Mass = 1f;
            WeaponPositionSpring.Speed = 1f;

            WeaponAngleSpring.DampingRatio = 2f;
            WeaponAngleSpring.Frequency = 2f;
            WeaponAngleSpring.Mass = 1f;
            WeaponAngleSpring.Speed = 1.3f;
            
            CameraRecoilSpring.DampingRatio = 1f;
            CameraRecoilSpring.Frequency = 5f;
            CameraRecoilSpring.Mass = 1f;
            CameraRecoilSpring.Speed = 1f;

            CameraAngleSpring.DampingRatio = CameraRecoilSettings.AngleSpringDampingRatio.Value;
            CameraAngleSpring.Frequency = CameraRecoilSettings.AngleSpringFrequency.Value;
            CameraAngleSpring.Mass = 1f;
            CameraAngleSpring.Speed = 1f;

            CameraPositionSpring.DampingRatio = 1f;
            CameraPositionSpring.Frequency = 5f;
            CameraPositionSpring.Mass = 1f;
            CameraPositionSpring.Speed = 1f;

            WeaponRollNoiseAngle.Speed = 2f;
            
            EnableCameraAngleFollow = CameraRecoilSettings.EnableAngleFollow.Value;
            CameraAngleFollowPitchMultiplier = CameraRecoilSettings.CameraRecoilPitchMultiplier.Value;
            CameraAngleFollowYawMultiplier = CameraRecoilSettings.CameraRecoilYawMultiplier.Value;

            _debugOverlayBg = new Texture2D(1, 1);
            _debugOverlayBg.SetPixel(0, 0, new Color(0f, 0f, 0f, 0.5f));
            _debugOverlayBg.Apply();
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            
            _timeSinceLastShot += dt;
            
            WeaponKickSpring.Update(dt);
            WeaponPositionSpring.Update(dt);
            WeaponAngleSpring.Update(dt);
            WeaponNoiseAngle.Update(dt);
            WeaponRollNoiseAngle.Update(dt);

            float pitch = WeaponAngleSpring.Position.x;
            float yaw = WeaponAngleSpring.Position.z;
            CameraRecoilSpring.Target = EnableCameraAngleFollow
                ? new Vector3(
                    pitch * CameraAngleFollowPitchMultiplier,
                    yaw * CameraAngleFollowYawMultiplier,
                    0)
                : Vector3.zero;
            
            CameraPositionSpring.Update(dt);
            CameraAngleSpring.Update(dt);
            CameraRecoilSpring.Update(dt);

            if (CurrentWeapon == null) return;
            bool isRecoilRecovering = IsRecoilRecovering();
            
            if (
                !AngleSprayPenalty.ApproxEquals(0f) &&
                isRecoilRecovering)
            {
                AngleSprayPenalty = Mathf.Lerp(AngleSprayPenalty, 0f, AngleRecoverySpeed * Time.deltaTime);
            }

            if (!AutoCompensationAmount.ApproxEquals(0f) &&
                isRecoilRecovering)
            {
                AutoCompensationAmount = Mathf.Lerp(AutoCompensationAmount, 0f, AutoCompensationRecoverySpeed * Time.deltaTime);
            }

            if (ProceduralWeaponAnimation.IsAiming)
            {
                _sprayPenaltyPitchModifier = Mathf.Lerp(_sprayPenaltyPitchModifier, 0.3f, 5f * Time.deltaTime);
                _sprayPenaltyYawModifier = Mathf.Lerp(_sprayPenaltyPitchModifier, 0.3f, 5f * Time.deltaTime);
            }
            else
            {
                _sprayPenaltyPitchModifier = Mathf.Lerp(_sprayPenaltyPitchModifier, 0.5f, 5f * Time.deltaTime);
                _sprayPenaltyYawModifier = Mathf.Lerp(_sprayPenaltyPitchModifier, 0.5f, 5f * Time.deltaTime);
            }
        }

        private bool IsRecoilRecovering()
        {
            return _timeSinceLastShot > PenaltyRecoveryDelayAfterShot;
        }
        
        private bool IsAutoCompRecovering()
        {
            return _timeSinceLastShot > AutoCompensationDelayAfterShot;
        }

        public void RecalculateRecoilForces(ProceduralWeaponAnimation pwa, Weapon weapon)
        {
            CurrentWeapon = weapon;
            
            CurrentCaliberData = weapon.GetCaliberData();
            RecoilModifierData recoilData = weapon.GetModifierData();
            float totalWeight = weapon.TotalWeight;
            
            IsPistol = weapon.IsPistol();
            HasStock = weapon.HasStock();
            IsBullpup = weapon.IsBullpup();
            
            float verticalKickModifier = recoilData.VerticalKickMultiplier;
            float horizontalKickModifier = recoilData.HorizontalKickMultiplier;
            
            float verticalKick = CurrentCaliberData.BaseVerticalKick * verticalKickModifier * BaseRecoilSettings.BaseKickMultiplier.Value.x;
            float horizontalKick = CurrentCaliberData.BaseHorizontalKick * horizontalKickModifier * BaseRecoilSettings.BaseKickMultiplier.Value.y;
            float rollKick = CurrentCaliberData.BaseRollKick;

            float verticalAngle = verticalKick * BaseRecoilSettings.WeaponKickToAngleMult.Value * BaseRecoilSettings.BaseAngleMultiplier.Value.x;
            float horizontalAngle = horizontalKick * BaseRecoilSettings.WeaponKickToAngleMult.Value * BaseRecoilSettings.BaseAngleMultiplier.Value.y;
            
            float caliberEnergy = new Vector2(CurrentCaliberData.BaseVerticalKick, CurrentCaliberData.BaseHorizontalKick).magnitude * 0.01f;
            
            float backwardsVertMult = 1f + BaseRecoilSettings.BackwardsToAngleRecoilModifier.Value.x * Mathf.Pow(PositionBackwardsForce, 2f);
            float backwardsHorMult = 1f + BaseRecoilSettings.BackwardsToAngleRecoilModifier.Value.y * Mathf.Pow(PositionBackwardsForce, 2f);
            verticalAngle *= backwardsVertMult;
            horizontalAngle *= backwardsHorMult;

            float backwardsRecoilClamped = Mathf.Clamp(CurrentCaliberData.BaseBackwardsRecoil, 0f, 4f);
            
            // set caliber kick and recoil properties
            KickPitchForce = verticalKick;
            KickYawForce = horizontalKick;
            KickRollForce = rollKick;

            // TODO: figure out a better way to handle recoildelta for attachments
            // probably use just foregrips, stocks and muzzle brakes to calculate recoil delta
            /*
            AnglePitchForce = verticalAngle + verticalAngle * weapon.RecoilDelta;
            AngleYawForce = horizontalAngle + horizontalAngle * weapon.RecoilDelta;
            */

            // calculate angle pitch reduction from attachments and weapon weight
            RecalculateWeaponWeightValues();
            AttachmentRecoilReduction = weapon.GetAttachmentRecoilReduction();
            AnglePitchForce = verticalAngle * Mathf.Clamp01(1f + AttachmentRecoilReduction) * WeaponWeightAngleMult;
            AngleYawForce = horizontalAngle * Mathf.Clamp01(1f + AttachmentRecoilReduction) * WeaponWeightAngleMult;
            
            PositionBackwardsForce = backwardsRecoilClamped;
            
            // calculate position spring damping and frequency from caliber backwards force
            float baseBackwardsFrequency = 5f;
            float finalPositionFrequency = baseBackwardsFrequency - (Mathf.Pow(CurrentCaliberData.BaseBackwardsRecoil, 2) * 0.025f);
            float baseBackwardsDamping = 1f;
            float finalBackwardsDamping = baseBackwardsDamping + (Mathf.Pow(CurrentCaliberData.BaseBackwardsRecoil, 2) * 0.01f);
            WeaponPositionSpring.Frequency = Mathf.Max(finalPositionFrequency, 1f);
            WeaponPositionSpring.DampingRatio = finalBackwardsDamping;
            
            // calculate weapon spray penalty recovery speed
            float angleRecoverySpeed = Mathf.Max(8f - Mathf.Exp(SprayPenaltySettings.WeightToPenaltyRecoveryModifier.Value * weapon.TotalWeight), 1f);
            AngleRecoverySpeed = angleRecoverySpeed;
            
            // calculate camera pitch/yaw visual recoil based on weapon backwards recoil amt
            camAng.x = PositionBackwardsForce * 4f;
            camAng.y = PositionBackwardsForce * 4f;
            
            // calculate vertical and horizontal kick based on weapon weight
            KickPitchForce *= Mathf.Max(1 - MathF.Pow(totalWeight, 2) * 0.005f, 0.2f);

            if (IsBullpup || HasStock)
            {
                PenaltyRecoveryDelayAfterShot = 0.2f;
            }
            else
            {
                PenaltyRecoveryDelayAfterShot = 0.7f;
            }
            
            // recoil stuff based on if weapon is pistol or not
            if (IsPistol)
            {
                recoilBackPosCamVertOffsetMult = 0f;
                PositionUpwardsForce = 0f;
                pwa.CameraSmoothRecoil = GeneralSettings.PistolCameraSnap.Value;
                WeaponKickSpring.DampingRatio = 1f;
            }
            else
            {
                recoilBackPosCamVertOffsetMult = -weapon.StockRecoilDelta;
                PositionUpwardsForce = PositionBackwardsForce * 0.07f;
                float cameraSnap = HasStock ? GeneralSettings.RifleCameraSnap.Value : GeneralSettings.RifleCameraSnapNoStock.Value;
                pwa.CameraSmoothRecoil = cameraSnap;
                WeaponKickSpring.DampingRatio = 0.4f;

                if (!HasStock)
                {
                    PositionUpwardsForce += caliberEnergy * 0.1f;
                }
            }

            LeftStanceController.CalculateShoulderSwapSpeed(totalWeight);
            pwa.CrankRecoil = GeneralSettings.CrankRecoil.Value;
        }

        private void RecalculateWeaponWeightValues()
        {
            float totalWeight = CurrentWeapon.TotalWeight;
            float weightDelta = Mathf.Clamp01(totalWeight / _maxWeaponWeight);

            // base values
            WeaponWeight = totalWeight;
            WeaponWeightAngleMult = 0.2f + 3f * Mathf.Exp(-totalWeight * 0.3f);
            WeaponWeightKickMult = 1f + 8f * Mathf.Exp(-totalWeight * 1.5f);
            
            // springs
            float weightFreqDamp = 2f - Mathf.Pow(weightDelta, 4);
            WeaponAngleSpring.DampingRatio = weightFreqDamp;
            WeaponAngleSpring.Frequency = weightFreqDamp;

            float weightSpeed = 1.3f - Mathf.Pow(weightDelta, 4);
            WeaponAngleSpring.Speed = weightSpeed;
        }
        
        // TODO: condense this with helper functions? ffs
        public void OnShoot()
        {
            _timeSinceLastShot = 0f;
            bool hasStock = HasStock || IsBullpup;
            
            ProceduralWeaponAnimation pwa = Player.ProceduralWeaponAnimation;
            float stancePenaltyMult = PlayerHelper.GetStanceMultiplier(Player.Pose);
            float adsPenaltyMult = pwa.IsAiming ? StanceSettings.AimingPenaltyMult.Value : StanceSettings.HipfirePenaltyMult.Value;
            float stockPenaltyMult = hasStock ? 1f : 2f;
            bool isMounted = pwa.IsMountedState || pwa.IsVerticalMounting;
            float mountPenaltyMult = isMounted ? StanceSettings.MountPenaltyMult.Value : 1f;

            float stanceAngleRecoilMult = PlayerHelper.GetStanceAngleRecoilMultiplier(Player.Pose);
            float adsAngleRecoilMult = pwa.IsAiming ? StanceSettings.AimingAngleRecoilMult.Value : StanceSettings.HipfireAngleRecoilMult.Value;
            float mountAngleRecoilMult = isMounted ? StanceSettings.MountAngleRecoilMult.Value : 1f;
            float angleRecoilStateMult = stanceAngleRecoilMult * adsAngleRecoilMult * mountAngleRecoilMult;
            
            float ammoRecoilModifier = (CurrentWeapon.CurrentAmmoTemplate?.ammoRec ?? 0f) * OnShotSettings.AmmoModifierMult.Value;
            float modifiedRecoilPitch = Mathf.Max(0f, AnglePitchForce + ammoRecoilModifier);
            float modifiedRecoilYaw = Mathf.Max(0f, AngleYawForce + ammoRecoilModifier);
            
            float backwardsRecoilCamAngMult = 1f + 0.05f * Mathf.Pow(PositionBackwardsForce, 2);

            float kickRoll = KickRollForce * Random.Range(0.7f, 1f);
            
            Vector3 recoilKickForce = new Vector3(-KickPitchForce, kickRoll, KickYawForce);
            Vector3 recoilAngForce = new Vector3(-modifiedRecoilPitch, AngleRollForce, modifiedRecoilYaw) * angleRecoilStateMult;
            Vector3 recoilPosForce = new Vector3(PositionSidewaysForce, PositionBackwardsForce, -PositionUpwardsForce);
            
            Vector3 camAngForce = Vector3.Scale(
                new Vector3(0, 0, camAng.z),
                CameraRecoilSettings.CameraRecoilImpulseMultiplier.Value) * backwardsRecoilCamAngMult;
            
            recoilKickForce.z *= Random.Range(-1f, 1f);
            recoilAngForce.z *= Random.Range(-1f, 1f);
            recoilPosForce.x *= Random.Range(-1f, 1f);
            
            if (hasStock)
            {
                recoilKickForce.x *= 0.7f;
                recoilKickForce.y *= 0.7f;
                recoilKickForce.z *= 0.7f;
                
                //recoilAngForce.x *= 1f;
                //recoilAngForce.y *= 1f;
                //recoilAngForce.z *= 1f;
                
                recoilPosForce.x *= 0.3f;
                recoilPosForce.y *= 0.7f;
                recoilPosForce.z *= 0.3f;

                // stupid bullpup "fix" because they cant equip buffer tubes or stocks
                if (IsBullpup)
                {
                    recoilAngForce.x *= 0.8f;
                    recoilAngForce.z *= 0.8f;
                }
            }
            else
            {
                recoilAngForce.x *= 1.3f;
                recoilAngForce.y *= 1.3f;
                recoilAngForce.z *= 1.3f;
            }

            /*
            if (IsPistol)
            {
                recoilKickForce.x *= 9f;
                recoilKickForce.z *= 3f;
            }*/
            
            recoilKickForce *= Random.Range(0.9f, 1.1f) * (1f - AutoCompensationAmount);
            
            recoilKickForce.x *= BarrelLengthKickMult;
            recoilKickForce.z *= BarrelLengthKickMult;
            
            recoilKickForce *= WeaponWeightKickMult;

            recoilKickForce = Vector3.Scale(recoilKickForce, OnShotSettings.FinalWeaponKickMult.Value);
            recoilKickForce.y *= Random.Range(0.5f, 1.5f);

            Vector3 fireportDir = Player.ProceduralWeaponAnimation.HandsContainer.Fireport.transform.forward;
            Vector3 weaponPosForceDir = Vector3.Scale(fireportDir, recoilPosForce).normalized * recoilPosForce.y;
            
            WeaponKickSpring.ApplyImpulse(recoilKickForce);
            WeaponPositionSpring.ApplyImpulse(weaponPosForceDir);
            WeaponAngleSpring.ApplyImpulse(recoilAngForce);
            
            CameraPositionSpring.ApplyImpulse(camPos);
            CameraAngleSpring.ApplyImpulse(camAngForce);

            if (SprayPenaltySettings.EnableSprayPenalty.Value)
            {
                float caliberEnergy = new Vector2(CurrentCaliberData.BaseVerticalKick, CurrentCaliberData.BaseHorizontalKick).magnitude * 0.01f * SprayPenaltySettings.CaliberEnergyToPenaltyModifier.Value;
                AngleSprayPenalty += (1f - Mathf.Exp(-CurrentWeapon.TotalWeight * SprayPenaltySettings.WeightToPenaltyModifier.Value)) * stockPenaltyMult * caliberEnergy * stancePenaltyMult * adsPenaltyMult * mountPenaltyMult;
                AngleSprayPenalty = Mathf.Clamp(AngleSprayPenalty, 0f, SprayPenaltySettings.MaxSprayPenaltyMult.Value);
            }

            if (IsFiringFullAuto() && !CurrentWeapon.IsStationaryWeapon)
            {
                float shotsPerSecondDelta = Mathf.Clamp01(CurrentWeapon.FireRate / 1200f);
                float autoCompPerShot = 0.05f + Mathf.Lerp(0f, 0.05f, shotsPerSecondDelta);
                AutoCompensationAmount = Mathf.Clamp(AutoCompensationAmount + autoCompPerShot, 0f, MaxAutoCompensationAmount);
            }
            
            RecalculateWeaponWeightValues();
        }

        public void ApplyComplexRotation(ProceduralWeaponAnimation pwa)
        {
            float dt = Time.deltaTime;
            
            _tempPos = pwa.HandsContainer.WeaponRootAnim.position;
            _tempRot = pwa.HandsContainer.WeaponRootAnim.rotation;
            _localRot = Quaternion.identity;

            float displacementStr = (float)_displacementStrField.GetValue(pwa);
            
            Vector3 handsRot = pwa.HandsContainer.HandsRotation.Get();
            Vector3 handSway = pwa.HandsContainer.SwaySpring.Value;
            Vector3 pivot = pwa.HandsContainer.WeaponRootAnim.TransformPoint(pwa.HandsContainer.RotationCenter);
            // wtf bsg
            Vector3 tremorOffset = pwa.Shootingg.CurrentRecoilEffect.HandRotationRecoilEffect.Offset;

            handsRot += displacementStr * (pwa.IsAiming ? pwa.AimingDisplacementStr : 1f) * new Vector3(handSway.x, 0f, handSway.z);
            handsRot += handSway;
            
            DeferredRotateCustomOrder(pwa, pivot, handsRot);

            // do recoil kick
            Vector3 recoilPivot = _tempPos + _tempRot * pwa.GetRecoilPivot();
            DeferredRotateCustomOrder(pwa, recoilPivot, WeaponKickSpring.Position);
            
            // do recoil angle
            DeferredRotateCustomOrder(pwa, recoilPivot, WeaponAngleSpring.Position);
            
            // do spray penalty and roll
            float verticalNoise = WeaponNoiseAngle.Position.x * AngleSprayPenalty * _sprayPenaltyPitchModifier * SprayPenaltySettings.RecoilSprayPenaltyMult.Value;
            float horizontalNoise = WeaponNoiseAngle.Position.y * AngleSprayPenalty * _sprayPenaltyYawModifier * SprayPenaltySettings.RecoilSprayPenaltyMult.Value;
            float rollNoise = _maxWeaponRollNoiseAng * WeaponRollNoiseAngle.Position.x * AngleSprayPenalty * _sprayPenaltyPitchModifier * SprayPenaltySettings.RollSprayPenaltyMult.Value;
            Vector3 sprayPenalty = new Vector3(verticalNoise, -rollNoise, horizontalNoise);
            DeferredRotateCustomOrder(pwa, recoilPivot, sprayPenalty);
            
            // do recoil position
            Vector3 recoilOffset = _tempRot * WeaponPositionSpring.Position;
            
            // do tremor rotation
            DeferredRotateCustomOrder(pwa, recoilPivot, tremorOffset);

            _tempPos += recoilOffset;
            
            ApplyAimingAlignment(dt);
            
            // current scope rotation
            Quaternion targetScopeRotation = (Quaternion)_targetScopeRotationField.GetValue(pwa);
            _scopeRot = Quaternion.Lerp(_scopeRot, pwa.IsAiming ? targetScopeRotation : Quaternion.identity, pwa.CameraSmoothTime * pwa.AimingSpeed * dt);
            
            pwa.HandsContainer.WeaponRootAnim.SetPositionAndRotation(_tempPos, _tempRot * _scopeRot);
        }
        
        private void DeferredRotateCustomOrder(ProceduralWeaponAnimation pwa, Vector3 worldPivot, Vector3 rotation)
        {
            _localRot = Quaternion.Euler(rotation.x, 0f, rotation.z) * Quaternion.Euler(0f, rotation.y, 0f) * _localRot;

            Quaternion quat1 = pwa.HandsContainer.WeaponRootAnim.parent.rotation * _localRot;
            Quaternion quat2 = quat1 * Quaternion.Inverse(_tempRot);
            Vector3 vec1 = _tempPos - worldPivot;
            vec1 = quat2 * vec1;

            _tempRot = quat1;
            _tempPos = worldPivot + vec1;
        }

        private void DeferredRotate(ProceduralWeaponAnimation pwa, Vector3 worldPivot, Vector3 rotation)
        {
            Quaternion quaternion = Quaternion.Euler(rotation);
            Quaternion temporaryRotation = quaternion * _tempRot;
            Vector3 vector = _tempPos - worldPivot;
            vector = quaternion * vector;
            _tempRot = temporaryRotation;
            _tempPos = worldPivot + vector;
        }
        
        private void ApplyAimingAlignment(float dt)
        {
            ProceduralWeaponAnimation pwa = Player.ProceduralWeaponAnimation;
            bool adjustCollimatorsToTrajectory = (bool)_adjustCollimatorsToTrajectoryField.GetValue(pwa);
            bool hasPairOfIrons = (bool)_hasPairOfIronsTransformsField.GetValue(pwa);

            if (adjustCollimatorsToTrajectory || hasPairOfIrons)
            {
                bool isAiming = pwa.IsAiming;
                float currentLosDeltaAngle = (float)_currentLosDeltaAngleField.GetValue(pwa);
                float losDeltaAngle = (float)_losDeltaAngleField.GetValue(pwa);

                float newCurrentLosDeltaAngle = Mathf.Lerp(currentLosDeltaAngle, isAiming ? losDeltaAngle : 0f, dt * 5f);
                _currentLosDeltaAngleField.SetValue(pwa, newCurrentLosDeltaAngle);

                if (Mathf.Abs((float)_currentLosDeltaAngleField.GetValue(pwa)) > 0.002f)
                {
                    float angle = (float)_currentLosDeltaAngleField.GetValue(pwa);
                    DeferredRotate(pwa, pwa.HandsContainer.Fireport.position, _tempRot * new Vector3(angle, 0f, 0f));
                }
            }
        }

        public void SetBarrelLength(float length)
        {
            BarrelLength = length;
            // holy magic numbers!!
            float lengthMult = 0.5f * Mathf.Exp(-length * 5f);
            lengthMult *= HasStock ? 0.5f : 1f;
            BarrelLengthKickMult = Mathf.Max(1f + lengthMult, 1f);
        }

        private bool IsFiringFullAuto()
        {
            return ProceduralWeaponAnimation != null && ProceduralWeaponAnimation.method_18();
        }
        
#if DEBUG
        private void OnGUI()
        {
            if (!DebugSettings.EnableDebugOverlay.Value) return;
            
            GUIStyle style = new GUIStyle(GUI.skin.label)
            {
                fontSize = 20,
                normal = {
                    textColor = Color.white,
                    background = _debugOverlayBg
                },
                
            };

            GUIStyle header = new GUIStyle(GUI.skin.label)
            {
                fontSize = 20,
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white }
            };

            GUIStyle divider = new GUIStyle(GUIStyle.none)
            {
                normal = { background = Texture2D.whiteTexture },
                margin = new RectOffset(0, 0, 5, 5),
                padding = new RectOffset(0, 0, 0, 0),
                fixedHeight = 1,
            };
            divider.normal.background = Texture2D.whiteTexture;
            
            GUILayout.BeginVertical(style);
            GUILayout.Label("Weapon parameters", header);
            GUILayout.Label($"Kick Pitch Force: {KickPitchForce:F2}");
            GUILayout.Label($"Kick Yaw Force: {KickYawForce:F2}");
            GUILayout.Label($"Kick Roll Force: {KickRollForce:F2}");
            GUILayout.Box(GUIContent.none, divider, GUILayout.ExpandWidth(true));
            GUILayout.Label($"Angle Pitch Force: {AnglePitchForce:F2}");
            GUILayout.Label($"Angle Pitch Force: {AngleYawForce:F2}");
            GUILayout.Label($"Angle Pitch Force: {AngleRollForce:F2}");
            GUILayout.Box(GUIContent.none, divider, GUILayout.ExpandWidth(true));
            GUILayout.Label($"Is Pistol: {IsPistol}");
            GUILayout.Label($"Has Stock: {HasStock}");
            GUILayout.Label($"Is Bullpup: {IsBullpup}");
            
            GUILayout.Label("Recoil parameters", header);
            GUILayout.Label($"Spray Penalty: {AngleSprayPenalty:F2}");
            GUILayout.Label($"Weapon Noise Angle: {WeaponNoiseAngle.Position.x * AngleSprayPenalty}, {WeaponNoiseAngle.Position.y * AngleSprayPenalty}");
            GUILayout.Label($"Penalty Recovery Speed: {AngleRecoverySpeed:F2}");
            GUILayout.Label($"Barrel Length: {BarrelLength:F2}");
            GUILayout.Label($"Barrel Length Kick Multiplier: {BarrelLengthKickMult:F2}");
            GUILayout.Label($"Auto-compensation Amount: {AutoCompensationAmount:F2}");
            GUILayout.Label($"Weight kick multiplier: {WeaponWeightKickMult:F2}");
            GUILayout.Label($"Weight angle multiplier: {WeaponWeightAngleMult:F2}");
            GUILayout.EndVertical();
            
            Rect rect = GUILayoutUtility.GetLastRect();
        }
#endif
    }
}
