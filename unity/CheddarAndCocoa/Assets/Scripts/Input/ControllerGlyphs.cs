using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.XInput;

namespace CheddarAndCocoa.Input
{
    /// <summary>
    /// Face-button labels that match the pad in the player's hands. Mapping is position-based
    /// (West=bark, North=interact, East=jump, South=wrestle) - only the printed sticker/glyph
    /// changes per device family so Xbox moms are not told to press a Switch "Y".
    /// </summary>
    public static class ControllerGlyphs
    {
        public enum FaceStyle
        {
            Keyboard,
            Xbox,
            PlayStation,
            Switch,
            Generic
        }

        public readonly struct FaceLabels
        {
            public readonly string Bark;
            public readonly string Interact;
            public readonly string Jump;
            public readonly string Wrestle;
            public readonly string StyleName;

            public FaceLabels(string bark, string interact, string jump, string wrestle, string styleName)
            {
                Bark = bark;
                Interact = interact;
                Jump = jump;
                Wrestle = wrestle;
                StyleName = styleName;
            }
        }

        public static FaceStyle DetectStyle(Gamepad pad)
        {
            if (pad == null) return FaceStyle.Keyboard;

            if (pad is XInputController) return FaceStyle.Xbox;
            if (pad is DualShockGamepad) return FaceStyle.PlayStation;

            string name = (pad.displayName ?? string.Empty) + " " + (pad.description.product ?? string.Empty);
            string lower = name.ToLowerInvariant();
            if (lower.Contains("dualshock") || lower.Contains("dualsense") || lower.Contains("playstation") ||
                lower.Contains("sony"))
                return FaceStyle.PlayStation;
            if (lower.Contains("xbox") || lower.Contains("xinput"))
                return FaceStyle.Xbox;
            if (lower.Contains("switch") || lower.Contains("joy-con") || lower.Contains("pro controller") ||
                lower.Contains("nintendo"))
                return FaceStyle.Switch;
            // Generic "Wireless Controller" on Apple platforms is usually DualSense / DualShock.
            if (lower.Contains("wireless controller"))
                return FaceStyle.PlayStation;
            return FaceStyle.Generic;
        }

        public static FaceStyle DetectPrimaryStyle()
        {
            if (Gamepad.current != null) return DetectStyle(Gamepad.current);
            if (Gamepad.all.Count > 0) return DetectStyle(Gamepad.all[0]);
            return FaceStyle.Keyboard;
        }

        public static FaceLabels LabelsFor(FaceStyle style) => style switch
        {
            FaceStyle.Xbox => new FaceLabels("X", "Y", "B", "A", "XBOX"),
            FaceStyle.PlayStation => new FaceLabels("□", "△", "○", "✕", "PLAYSTATION"),
            FaceStyle.Switch => new FaceLabels("Y", "X", "A", "B", "SWITCH"),
            FaceStyle.Keyboard => new FaceLabels("SPACE", "E", "L-SHIFT", "Q", "KEYBOARD"),
            _ => new FaceLabels("WEST", "NORTH", "EAST", "SOUTH", "CONTROLLER"),
        };

        public static FaceLabels PrimaryLabels() => LabelsFor(DetectPrimaryStyle());

        public static string PadGuideTitle(FaceStyle style) => style switch
        {
            FaceStyle.Xbox => "XBOX CONTROLLER",
            FaceStyle.PlayStation => "PLAYSTATION CONTROLLER",
            FaceStyle.Switch => "NINTENDO SWITCH CONTROLLER",
            FaceStyle.Keyboard => "KEYBOARD",
            _ => "CONTROLLER",
        };

        public static string OneLineControls(FaceStyle style)
        {
            var labels = LabelsFor(style);
            if (style == FaceStyle.Keyboard)
                return "P1: WASD + Space bark / E use  •  P2: Arrows + Enter bark / R-Shift use";
            return $"Left stick moves  •  {labels.Bark} bark  •  {labels.Interact} use  •  {labels.Jump} jump  •  {labels.Wrestle} play";
        }

        public static string HostOpeningLine(FaceStyle style)
        {
            var labels = LabelsFor(style);
            if (style == FaceStyle.Keyboard)
                return "Cheddar is chaos; Cocoa is the queen. WASD/Arrows move, Space/Enter bark, E/R-Shift interact. Follow your dog's arrow and talk to each other.";
            return $"Cheddar is chaos; Cocoa is the queen. Left stick moves, {labels.Bark} barks, {labels.Interact} interacts. Follow your dog's arrow and talk to each other.";
        }

        /// <summary>End-card hints prefer pad language when any pad is connected.</summary>
        public static bool PreferPadHints => Gamepad.all.Count > 0 || Gamepad.current != null;

        /// <summary>True when no pad is connected and keyboard hints should stay visible.</summary>
        public static bool PreferKeyboardHints() => !PreferPadHints;
    }
}
