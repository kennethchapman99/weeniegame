using CheddarAndCocoa.Game;
using NUnit.Framework;
using UnityEngine;

namespace CheddarAndCocoa.Tests
{
    /// <summary>
    /// Living-room presentation contracts that must stay true for Apple TV couch distance without
    /// requiring a tvOS player in CI.
    /// </summary>
    public sealed class TvPresentationPlayModeTests
    {
        [Test]
        public void SafeRect_InsetsByRequestedFraction()
        {
            Rect safe = TvPresentation.SafeRect(1920f, 1080f, 0.06f);
            Assert.AreEqual(1920f * 0.06f, safe.x, 0.01f);
            Assert.AreEqual(1080f * 0.06f, safe.y, 0.01f);
            Assert.AreEqual(1920f * 0.88f, safe.width, 0.01f);
            Assert.AreEqual(1080f * 0.88f, safe.height, 0.01f);
        }

        [Test]
        public void FitPanelInSafeArea_KeepsCardInsideOverscanMargin()
        {
            Rect panel = TvPresentation.FitPanelInSafeArea(1920f, 1080f, 1600f, 900f, margin: 8f, insetFraction: 0.06f);
            Rect safe = TvPresentation.SafeRect(1920f, 1080f, 0.06f);
            Assert.GreaterOrEqual(panel.xMin, safe.xMin - 0.01f);
            Assert.GreaterOrEqual(panel.yMin, safe.yMin - 0.01f);
            Assert.LessOrEqual(panel.xMax, safe.xMax + 0.01f);
            Assert.LessOrEqual(panel.yMax, safe.yMax + 0.01f);
        }

        [Test]
        public void FamilyNightShortcut_AcceptsKeyboardF10()
        {
            // pad null: keyboard F10 still starts Family Night on Mac playtests.
            Assert.IsFalse(GameManager.IsFamilyNightShortcutPressed(null, null));
        }

        [Test]
        public void LivingRoomControlsHint_NamesControllerFamilyNight()
        {
            StringAssert.Contains("Family Night", TvPresentation.LivingRoomControlsHint);
            StringAssert.Contains("LB", TvPresentation.LivingRoomControlsHint);
            StringAssert.Contains("LB / F10", FamilyPlayAssist.FamilyNightShortcutLabel);
            StringAssert.Contains("Backyard", TvPresentation.LibraryControlsHint);
        }

        [Test]
        public void AppleTvIdentity_MatchesFreePersonalTeamInstaller()
        {
            Assert.AreEqual("F5ZZA7DVR5", TvPresentation.ApplePersonalTeamId);
            Assert.AreEqual("com.kennethchapman.cheddarandcocoa", TvPresentation.TvOSBundleId);
            Assert.AreEqual("Assets/Scenes/ArenaScene.unity", TvPresentation.ArenaScenePath);
        }
    }
}
