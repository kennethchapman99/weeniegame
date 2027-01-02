using UnityEngine;

namespace CheddarAndCocoa.Game
{
    /// <summary>
    /// Living-room presentation helpers for Apple TV / couch distance. Pure math so PlayMode tests
    /// can pin TV-safe insets without a tvOS player. Critical UI stays inside a ~5-6% overscan
    /// margin and fonts bump for 10-foot readability.
    /// </summary>
    public static class TvPresentation
    {
        public const float DefaultSafeInsetFraction = 0.06f;
        public const int CouchFontBumpPoints = 6;
        public const float StickNavigateThreshold = 0.55f;
        public const float StickNavigateRepeatSeconds = 0.28f;

        /// <summary>Free Apple Personal Team used by <c>scripts/install-to-appletv.sh</c>.</summary>
        public const string ApplePersonalTeamId = "F5ZZA7DVR5";
        public const string TvOSBundleId = "com.kennethchapman.cheddarandcocoa";
        public const string ArenaScenePath = "Assets/Scenes/ArenaScene.unity";

        public static bool IsAppleTvPlatform =>
#if UNITY_TVOS
            true;
#else
            Application.platform == RuntimePlatform.tvOS;
#endif

        /// <summary>
        /// True for the shipped living-room player. Editor play mode stays desktop-tight unless a
        /// test forces the safe inset explicitly.
        /// </summary>
        public static bool UseTelevisionSafeArea => IsAppleTvPlatform;

        public static float SafeInsetFraction => UseTelevisionSafeArea ? DefaultSafeInsetFraction : 0f;

        public static int FontBump => UseTelevisionSafeArea ? CouchFontBumpPoints : 0;

        public static Rect SafeRect(float width, float height, float insetFraction = -1f)
        {
            float inset = insetFraction >= 0f ? insetFraction : SafeInsetFraction;
            float padX = width * inset;
            float padY = height * inset;
            return new Rect(padX, padY, Mathf.Max(1f, width - padX * 2f), Mathf.Max(1f, height - padY * 2f));
        }

        public static Rect FitPanelInSafeArea(float screenWidth, float screenHeight,
            float desiredWidth, float desiredHeight, float margin = 8f, float insetFraction = -1f)
        {
            Rect safe = SafeRect(screenWidth, screenHeight, insetFraction);
            float availableWidth = Mathf.Max(1f, safe.width - margin * 2f);
            float availableHeight = Mathf.Max(1f, safe.height - margin * 2f);
            float width = Mathf.Min(desiredWidth, availableWidth);
            float height = Mathf.Min(desiredHeight, availableHeight);
            return new Rect(
                safe.x + (safe.width - width) * 0.5f,
                safe.y + (safe.height - height) * 0.5f,
                width,
                height);
        }

        public static int BumpFont(int baseSize) => baseSize + FontBump;

        public static string LivingRoomControlsHint =>
            "A starts Family Night  •  D-pad chooses  •  More Adventures in the list  •  LB also starts Family Night  •  Menu / B back";

        public static string LibraryControlsHint =>
            "D-pad / stick choose  •  A starts  •  Y highlights Backyard  •  Menu / B back to Family Night";
    }
}
