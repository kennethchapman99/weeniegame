using UnityEngine;

namespace CheddarAndCocoa.Game
{
    /// <summary>
    /// Session-scoped family/couch helpers that make the whole arena kinder for mixed-age play
    /// without rewriting mission controllers. Puppy Mode stretches time, softens pressure, widens
    /// readable ranges, and invites help sooner. Family Night is the curated kid-friendly playlist.
    /// </summary>
    public static class FamilyPlayAssist
    {
        public const float PuppyTimeMultiplier = 1.5f;
        public const float PuppyHazardDelayMultiplier = 1.45f;
        public const float PuppyHazardSpeedMultiplier = 0.72f;
        public const float PuppyRangeMultiplier = 1.28f;
        public const float PuppyPenaltyMultiplier = 0.5f;
        public const float PuppyUnitedBarkWindowMultiplier = 1.35f;
        public const float PuppyTravelAssistEngageMultiplier = 0.75f;
        public const float PuppyTravelAssistSpeedBoost = 1.2f;
        public const float PuppyGuidanceTier1Seconds = 8f;
        public const float PuppyGuidanceTier2Seconds = 16f;
        public const float PuppyGuidanceTier3Seconds = 28f;

        /// <summary>
        /// Curated family playlist: teach dogs → big laugh → easy comedy → leash comedy → personal
        /// finale. Matches the Family Showcase host card without requiring F-key memory.
        /// </summary>
        public static readonly GameManager.MissionVariant[] FamilyNightOrder =
        {
            GameManager.MissionVariant.BackyardRescue,
            GameManager.MissionVariant.KitchenFoodFrenzy,
            GameManager.MissionVariant.WeenieRoundup,
            GameManager.MissionVariant.LeashWalk,
            GameManager.MissionVariant.OperationPeeBreak,
        };

        public static string FamilyNightShortcutLabel =>
            "Family Night: A (home) or LB / F10 starts Backyard → Kitchen → Weenies → Walkies → Pee";

        public static bool IsFamilyNightMission(GameManager.MissionVariant variant)
        {
            for (int i = 0; i < FamilyNightOrder.Length; i++)
                if (FamilyNightOrder[i] == variant) return true;
            return false;
        }

        public static int IndexInFamilyNight(GameManager.MissionVariant variant)
        {
            for (int i = 0; i < FamilyNightOrder.Length; i++)
                if (FamilyNightOrder[i] == variant) return i;
            return -1;
        }

        public static GameManager.MissionVariant NextFamilyNightMission(GameManager.MissionVariant current)
        {
            int index = IndexInFamilyNight(current);
            if (index < 0) return FamilyNightOrder[0];
            return FamilyNightOrder[Mathf.Min(index + 1, FamilyNightOrder.Length - 1)];
        }

        public static float ScaleTime(float seconds, bool puppyMode) =>
            puppyMode ? seconds * PuppyTimeMultiplier : seconds;

        public static float ScaleHazardDelay(float seconds, bool puppyMode) =>
            puppyMode ? seconds * PuppyHazardDelayMultiplier : seconds;

        public static float ScaleHazardSpeed(float speed, bool puppyMode) =>
            puppyMode ? speed * PuppyHazardSpeedMultiplier : speed;

        public static float ScaleRange(float range, bool puppyMode) =>
            puppyMode ? range * PuppyRangeMultiplier : range;

        public static int ScalePenalty(int penalty, bool puppyMode) =>
            puppyMode ? Mathf.Max(0, Mathf.RoundToInt(penalty * PuppyPenaltyMultiplier)) : penalty;

        public static float ScaleUnitedBarkWindow(float window, bool puppyMode) =>
            puppyMode ? window * PuppyUnitedBarkWindowMultiplier : window;

        public static void ApplyPuppyGuidance(MissionGuidanceEscalation guidance, bool puppyMode,
            int tierCap, float tier1, float tier2, float tier3)
        {
            if (guidance == null) return;
            if (!puppyMode)
            {
                guidance.Configure(tierCap, tier1, tier2, tier3);
                return;
            }

            guidance.Configure(
                tierCap,
                Mathf.Min(tier1, PuppyGuidanceTier1Seconds),
                Mathf.Min(tier2, PuppyGuidanceTier2Seconds),
                Mathf.Min(tier3, PuppyGuidanceTier3Seconds));
        }
    }
}
