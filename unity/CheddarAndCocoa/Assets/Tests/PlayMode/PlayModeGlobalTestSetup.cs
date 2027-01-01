using NUnit.Framework;
using CheddarAndCocoa.Game;
using CheddarAndCocoa.Input;

// Assembly-wide (no namespace) so it covers every test namespace in this assembly.
// The sniff-around lead-in freezes the mission clock for several real-time seconds after
// StartMission; headless batchmode deltaTime is tiny, so the existing deterministic tests would
// stall inside it. They exercise the post-GO game, so the lead-in defaults to disabled here and
// LeadInPlayModeTests re-enables it explicitly to pin the lead-in contract itself.
[SetUpFixture]
public sealed class PlayModeGlobalTestSetup
{
    [OneTimeSetUp]
    public void DisableLeadInForLegacySuite()
    {
        GameManager.LeadInSecondsOverride = 0f;
        // Puppy Mode is ON for real family play, but it stretches clocks/ranges/guidance. Keep the
        // deterministic suite on authored mission numbers unless a family-assist test opts in.
        GameManager.SuppressPuppyModeForTests = true;
        GamepadPlayerInput.BuddyPadMode = false;
    }

    [OneTimeTearDown]
    public void RestoreLeadInDefault()
    {
        GameManager.LeadInSecondsOverride = null;
        GameManager.SuppressPuppyModeForTests = false;
        GamepadPlayerInput.BuddyPadMode = false;
    }
}
