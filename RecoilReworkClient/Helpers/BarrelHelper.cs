using System;
using System.Collections.Generic;
using UnityEngine;

namespace RecoilReworkClient.Helpers
{
    public static class BarrelHelper
    {
        // keeps underbarrel launchers out of the muzzle search
        private const float MaxBoreOffset = 0.03f;

        private static readonly List<Transform> _transforms = new List<Transform>();

        // everything is measured in weapon bone space, the first person arms are squashed by fov
        public static bool TryGetChamber(Transform weapon, Transform fireport, out Vector3 chamber)
        {
            chamber = Vector3.zero;
            if (!weapon || !fireport) return false;

            GetBore(weapon, fireport, out Vector3 muzzle, out Vector3 direction);
            float closest = float.MaxValue;

            weapon.GetComponentsInChildren(true, _transforms);
            foreach (Transform transform in _transforms)
            {
                if (!transform.name.StartsWith("patron_in_weapon", StringComparison.OrdinalIgnoreCase)) continue;

                // a launchers chamber is further from the bore than the guns own
                Vector3 position = weapon.InverseTransformPoint(transform.position);
                float boreOffset = Vector3.ProjectOnPlane(position - muzzle, direction).sqrMagnitude;
                if (boreOffset >= closest) continue;

                closest = boreOffset;
                chamber = position;
            }

            _transforms.Clear();
            return closest < float.MaxValue;
        }

        public static float GetBarrelLength(Transform weapon, Transform fireport, Vector3 chamber)
        {
            GetBore(weapon, fireport, out Vector3 muzzle, out Vector3 direction);
            float extension = 0f;

            // fireport stays on the barrel, suppressors only mark their tip with a muzzleflash
            weapon.GetComponentsInChildren(true, _transforms);
            foreach (Transform transform in _transforms)
            {
                if (!transform.name.StartsWith("muzzleflash", StringComparison.OrdinalIgnoreCase)) continue;

                Vector3 offset = weapon.InverseTransformPoint(transform.position) - muzzle;
                if (Vector3.ProjectOnPlane(offset, direction).magnitude > MaxBoreOffset) continue;

                extension = Mathf.Max(extension, Vector3.Dot(offset, direction));
            }

            _transforms.Clear();
            return Mathf.Max(0f, Vector3.Dot(muzzle - chamber, direction) + extension);
        }

        private static void GetBore(Transform weapon, Transform fireport, out Vector3 muzzle, out Vector3 direction)
        {
            // fireport shoots down its -y
            muzzle = weapon.InverseTransformPoint(fireport.position);
            direction = (weapon.InverseTransformPoint(fireport.TransformPoint(Vector3.down)) - muzzle).normalized;
        }
    }
}
