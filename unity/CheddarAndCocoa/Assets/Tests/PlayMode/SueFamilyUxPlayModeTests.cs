using System.Collections;
using System.IO;
using CheddarAndCocoa.Bootstrap;
using CheddarAndCocoa.Game;
using CheddarAndCocoa.Input;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CheddarAndCocoa.Tests
{
    /// <summary>
    /// Sue-facing family UX: Family Night home CTA, fridge persistence, glyph helper, and Family
    /// Night completion routing.
    /// </summary>
    public sealed class SueFamilyUxPlayModeTests
    {
        private GameManager _game;

        [UnityTest]
        public IEnumerator ColdStart_ShowsFamilyNightHome_NotPeeBreak()
        {
            yield return BootArena();

            Assert.IsFalse(_game.MissionSelectLibraryOpen);
            Assert.AreEqual(0, _game.MissionSelectHomeFocus);
            Assert.AreEqual(GameManager.MissionVariant.BackyardRescue, _game.SelectedMissionVariant);
            Assert.AreEqual(GameManager.MissionVariant.BackyardRescue, _game.CouchTestFocusVariant);

            var screen = Object.FindFirstObjectByType<MissionSelectScreen>();
            Assert.IsNotNull(screen);
            Assert.IsTrue(screen.HomeVisible);
            Assert.That(screen.FamilyNightButtonText, Does.Contain("FAMILY NIGHT"));
        }

        [UnityTest]
        public IEnumerator FamilyNightComplete_ShowsCelebration_OnFinalNext()
        {
            yield return BootArena();

            _game.StartFamilyNight();
            yield return null;
            Assert.AreEqual(GameManager.MissionVariant.BackyardRescue, _game.ActiveMissionVariant);

            // Advance through playlist with ForceGameOver + Next until Pee Break.
            for (int i = 0; i < FamilyPlayAssist.FamilyNightOrder.Length - 1; i++)
            {
                _game.ForceGameOver();
                yield return null;
                _game.ChooseNextMission();
                yield return null;
                Assert.IsTrue(_game.FamilyNightActive);
                Assert.AreEqual(FamilyPlayAssist.FamilyNightOrder[i + 1], _game.ActiveMissionVariant);
            }

            Assert.AreEqual(GameManager.MissionVariant.OperationPeeBreak, _game.ActiveMissionVariant);
            _game.ForceGameOver();
            yield return null;
            _game.ChooseNextMission();
            yield return null;

            Assert.IsTrue(_game.FamilyNightCompleteVisible);
            Assert.That(_game.FamilyNightCompleteHeadline, Does.Contain("FAMILY NIGHT COMPLETE"));
            Assert.That(_game.FamilyNightCompleteSummary, Does.Contain("You did it"));
        }

        [UnityTest]
        public IEnumerator FridgeScoreboard_PersistsMissionBest()
        {
            string path = Path.Combine(Application.temporaryCachePath, "fridge-test-" + System.Guid.NewGuid().ToString("N") + ".json");
            try
            {
                var fridge = FridgeScoreboard.Load(path);
                Assert.IsTrue(fridge.RecordMissionResult(GameManager.MissionVariant.KitchenFoodFrenzy, 1200, 3, "Pawfect", true));
                Assert.IsFalse(fridge.RecordMissionResult(GameManager.MissionVariant.KitchenFoodFrenzy, 800, 2, "Hero", true),
                    "Lower score/stars must not overwrite the fridge magnet.");

                var reloaded = FridgeScoreboard.Load(path);
                Assert.IsTrue(reloaded.TryGetMissionBest(GameManager.MissionVariant.KitchenFoodFrenzy, out var best));
                Assert.AreEqual(1200, best.BestScore);
                Assert.AreEqual(3, best.BestStars);
                Assert.That(reloaded.HomeSummaryLine(), Does.Contain("Fridge"));
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
            }

            yield break;
        }

        [Test]
        public void ControllerGlyphs_XboxAndKeyboard_DisagreeOnFaceLetters()
        {
            var xbox = ControllerGlyphs.LabelsFor(ControllerGlyphs.FaceStyle.Xbox);
            var keyboard = ControllerGlyphs.LabelsFor(ControllerGlyphs.FaceStyle.Keyboard);
            Assert.AreEqual("X", xbox.Bark);
            Assert.AreEqual("Y", xbox.Interact);
            Assert.AreEqual("SPACE", keyboard.Bark);
            StringAssert.Contains("X barks", ControllerGlyphs.HostOpeningLine(ControllerGlyphs.FaceStyle.Xbox));
            StringAssert.DoesNotContain("Y barks", ControllerGlyphs.HostOpeningLine(ControllerGlyphs.FaceStyle.Xbox));
        }

        private IEnumerator BootArena()
        {
            foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
                Object.Destroy(go);
            yield return null;

            new GameObject("Boot").AddComponent<ArenaBootstrap>();
            yield return null;

            _game = Object.FindFirstObjectByType<GameManager>();
            Assert.IsNotNull(_game);
        }
    }
}
