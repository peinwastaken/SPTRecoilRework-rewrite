using RecoilReworkClient.Config.Settings;
using System;
using UnityEngine;

namespace RecoilReworkClient.Controllers.Debug
{
    public class RecoilControllerDebugOverlay(IntPtr pointer) : MonoBehaviour(pointer)
    {
        public static RecoilControllerDebugOverlay Instance;

        // font size setting is in 270p units so it reads the same at any resolution
        private const float ReferenceHeight = 270f;

        private int _fontSize;
        private Texture2D _background;
        private GUIStyle _boxStyle;
        private GUIStyle _labelStyle;
        private GUIStyle _headerStyle;
        private GUIStyle _dividerStyle;

        private void Awake()
        {
            Instance = this;

            _background = new Texture2D(1, 1);
            _background.SetPixel(0, 0, new Color(0f, 0f, 0f, 0.5f));
            _background.Apply();

            UpdateFontSize(DebugSettings.DebugOverlayFontSize.Value);
            ToggleVisibility(DebugSettings.EnableDebugOverlay.Value);
        }

        private void OnDestroy()
        {
            Destroy(_background);

            if (Instance == this)
            {
                Instance = null;
            }
        }

        // disabled behaviours dont get OnGUI, so the overlay costs nothing while hidden
        public void ToggleVisibility(bool visible)
        {
            enabled = visible;
        }

        public void UpdateFontSize(int fontSize)
        {
            _fontSize = fontSize;
        }

        private void OnGUI()
        {
            RecoilController controller = RecoilController.Instance;
            if (!controller) return;

            UpdateStyles();

            GUILayout.BeginVertical(_boxStyle);

            GUILayout.Label("Weapon parameters", _headerStyle);
            Line($"Kick Pitch Force: {controller.KickPitchForce:F2}");
            Line($"Kick Yaw Force: {controller.KickYawForce:F2}");
            Line($"Kick Roll Force: {controller.KickRollForce:F2}");
            Divider();
            Line($"Angle Pitch Force: {controller.AnglePitchForce:F2}");
            Line($"Angle Yaw Force: {controller.AngleYawForce:F2}");
            Line($"Angle Roll Force: {controller.AngleRollForce:F2}");
            Divider();
            Line($"Is Pistol: {controller.IsPistol}");
            Line($"Has Stock: {controller.HasStock}");
            Line($"Is Bullpup: {controller.IsBullpup}");

            GUILayout.Label("Recoil parameters", _headerStyle);
            Vector3 noise = controller.WeaponNoiseAngle.Position * controller.AngleSprayPenalty;
            Line($"Spray Penalty: {controller.AngleSprayPenalty:F2}");
            Line($"Weapon Noise Angle: {noise.x:F2}, {noise.y:F2}");
            Line($"Penalty Recovery Speed: {controller.AngleRecoverySpeed:F2}");
            Line($"Barrel Length: {controller.BarrelLength:F2}");
            Line($"Barrel Length Kick Multiplier: {controller.BarrelLengthKickMult:F2}");
            Line($"Auto-compensation Amount: {controller.AutoCompensationAmount:F2}");
            Line($"Weight Kick Multiplier: {controller.WeaponWeightKickMult:F2}");
            Line($"Weight Angle Multiplier: {controller.WeaponWeightAngleMult:F2}");

            GUILayout.EndVertical();
        }

        private void Line(string text)
        {
            GUILayout.Label(text, _labelStyle);
        }

        private void Divider()
        {
            GUILayout.Box(GUIContent.none, _dividerStyle, GUILayout.ExpandWidth(true));
        }

        // GUI.skin only exists inside OnGUI
        private void UpdateStyles()
        {
            if (_boxStyle == null)
            {
                _boxStyle = new GUIStyle(GUI.skin.label) { normal = { background = _background } };
                _labelStyle = new GUIStyle(GUI.skin.label) { wordWrap = false, normal = { textColor = Color.white } };
                _headerStyle = new GUIStyle(_labelStyle) { fontStyle = FontStyle.Bold };
                _dividerStyle = new GUIStyle(GUIStyle.none)
                {
                    normal = { background = Texture2D.whiteTexture },
                    margin = new RectOffset(0, 0, 5, 5),
                    fixedHeight = 1
                };
            }

            int pixels = Mathf.Max(1, Mathf.RoundToInt(_fontSize * Screen.height / ReferenceHeight));
            _labelStyle.fontSize = pixels;
            _headerStyle.fontSize = pixels;
        }
    }
}
