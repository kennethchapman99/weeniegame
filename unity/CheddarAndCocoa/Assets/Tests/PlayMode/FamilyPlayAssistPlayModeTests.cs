using System.Collections;
using CheddarAndCocoa.Bootstrap;
using CheddarAndCocoa.Game;
using CheddarAndCocoa.Input;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CheddarAndCocoa.Tests
{
    /// <summary>
    /// Family / kid-friendly session assists: Puppy Mode stretches clocks and softens pressure,
    /// Buddy Pad shares one controller across both dogs, and Family Night advances the curated
    /// playlist after a clear.
    /// </summary>
    public sealed class FamilyPlayAssistPlayModeTests
    {
        private GameManager _game;

        [UnityTest]
        public IEnumerator PuppyMode_DefaultsOn_AndStretchesRoundClock()
        {
            yield return BootArena();
            bool previous = GameManager.SuppressPuppyModeForTests;
            GameManager.SuppressPuppyModeForTests = false;
            try
            {
                Assert.IsTrue(_game.PuppyModeEnabled, "Puppy Mode should default ON for family first sessions.");
                Assert.IsTrue(_game.PuppyAssistActive);

                var definition = GameManager.BuildMissionDefinition(GameManager.MissionVariant.BackyardRescue);
                _game.StartMission(GameManager.MissionVariant.BackyardRescue);
                yield return null;

                float expected = FamilyPlayAssist.ScaleTime(definition.RoundSeconds, true);
                Assert.AreEqual(expected, _game.RoundDuration, 0.01f,
                    "Puppy Mode must multiply the mission clock so kids get more discovery time.");
                Assert.AreEqual(expected, _game.TimeRemaining, 0.01f);
            }
            finally
            {
                GameManager.SuppressPuppyModeForTests = previous;
            }
        }

        [UnityTest]
        public IEnumerator PuppyMode_Off_RestoresBaseRoundClock()
        {
            yield return BootArena();
            bool previous = GameManager.SuppressPuppyModeForTests;
            GameManager.SuppressPuppyModeForTests = false;
            try
            {
                _game.SetPuppyModeEnabled(false);
                Assert.IsFalse(_game.PuppyAssistActive);
                var definition = GameManager.BuildMissionDefinition(GameManager.MissionVariant.BackyardRescue);
                _game.StartMission(GameManager.MissionVariant.BackyardRescue);
                yield return null;

                Assert.AreEqual(definition.RoundSeconds, _game.RoundDuration, 0.01f);
                Assert.AreEqual(definition.RoundSeconds, _game.TimeRemaining, 0.01f);
            }
            finally
            {
                GameManager.SuppressPuppyModeForTests = previous;
            }
        }

        [UnityTest]
        public IEnumerator BuddyPad_Toggle_PropagatesToSharedInputFlag()
        {
            yield return BootArena();

            Assert.IsFalse(_game.BuddyPadEnabled);
            Assert.IsFalse(GamepadPlayerInput.BuddyPadMode);

            _game.SetBuddyPadEnabled(true);
            Assert.IsTrue(_game.BuddyPadEnabled);
            Assert.IsTrue(GamepadPlayerInput.BuddyPadMode,
                "Buddy Pad must flip the shared GamepadPlayerInput flag so both dogs share one pad.");

            _game.SetBuddyPadEnabled(false);
            Assert.IsFalse(GamepadPlayerInput.BuddyPadMode);
        }

        [UnityTest]
        public IEnumerator FamilyNight_StartsBackyard_AndContinuesThroughPlaylist()
        {
            yield return BootArena();

            _game.StartFamilyNight();
            yield return null;

            Assert.IsTrue(_game.FamilyNightActive);
            Assert.AreEqual(GameManager.MissionVariant.BackyardRescue, _game.ActiveMissionVariant);

            // ForceGameOver is the cheapest universal "attempted" marker; Family Night Next should
            // still advance through the curated playlist rather than MissionOrder showcase order.
            _game.ForceGameOver();
            yield return null;
            _game.ChooseNextMission();
            yield return null;

            Assert.IsTrue(_game.FamilyNightActive);
            Assert.AreEqual(GameManager.MissionVariant.KitchenFoodFrenzy, _game.ActiveMissionVariant);
        }

        [UnityTest]
        public IEnumerator FamilyPlayAssist_Scalers_AreKidFriendlyAndDeterministic()
        {
            Assert.AreEqual(5, FamilyPlayAssist.FamilyNightOrder.Length);
            Assert.AreEqual(GameManager.MissionVariant.BackyardRescue, FamilyPlayAssist.FamilyNightOrder[0]);
            Assert.AreEqual(GameManager.MissionVariant.OperationPeeBreak, FamilyPlayAssist.FamilyNightOrder[4]);
            Assert.AreEqual(135f, FamilyPlayAssist.ScaleTime(90f, true), 0.01f);
            Assert.AreEqual(90f, FamilyPlayAssist.ScaleTime(90f, false), 0.01f);
            Assert.AreEqual(25, FamilyPlayAssist.ScalePenalty(50, true));
            Assert.Greater(FamilyPlayAssist.ScaleRange(4f, true), 4f);
            Assert.Less(FamilyPlayAssist.ScaleHazardSpeed(1.9f, true), 1.9f);
            yield break;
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
