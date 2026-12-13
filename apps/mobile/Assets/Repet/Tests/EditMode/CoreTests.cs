using NUnit.Framework;
using UnityEngine;

namespace Repet.Core.Tests
{
    public class ViewModeSelectorTests
    {
        [TestCase(ArAvailability.Supported, false, PetViewMode.WorldTracking6DoF)]
        [TestCase(ArAvailability.Supported, true, PetViewMode.WorldTracking6DoF)]
        [TestCase(ArAvailability.Unsupported, true, PetViewMode.Overlay3DoF)]
        [TestCase(ArAvailability.NeedsInstall, true, PetViewMode.Overlay3DoF)]
        [TestCase(ArAvailability.Unknown, true, PetViewMode.Overlay3DoF)]
        [TestCase(ArAvailability.Unsupported, false, PetViewMode.Static)]
        public void Select(ArAvailability availability, bool hasCamera, PetViewMode expected)
        {
            Assert.AreEqual(expected, ViewModeSelector.Select(availability, hasCamera));
        }
    }

    public class GestureMathTests
    {
        [Test]
        public void PinchDoublesScale()
        {
            Assert.AreEqual(1.6f, GestureMath.PinchScale(100f, 200f, 0.8f), 1e-4f);
        }

        [Test]
        public void PinchIsClamped()
        {
            Assert.AreEqual(GestureMath.MaxScale, GestureMath.PinchScale(100f, 1000f, 1f), 1e-4f);
            Assert.AreEqual(GestureMath.MinScale, GestureMath.PinchScale(100f, 1f, 1f), 1e-4f);
        }

        [Test]
        public void PinchWithZeroStartKeepsScale()
        {
            Assert.AreEqual(1.2f, GestureMath.PinchScale(0f, 50f, 1.2f), 1e-4f);
        }

        [Test]
        public void DragAcrossFullWidthIsOneTurn()
        {
            Assert.AreEqual(-360f, GestureMath.DragYawDegrees(800f, 800f), 1e-3f);
            Assert.AreEqual(0f, GestureMath.DragYawDegrees(10f, 0f), 1e-6f);
        }

        [Test]
        public void WheelScalesAndClamps()
        {
            Assert.AreEqual(1.1f, GestureMath.WheelScale(1f, 1f), 1e-4f);
            Assert.AreEqual(GestureMath.MaxScale, GestureMath.WheelScale(1f, 100f), 1e-4f);
            Assert.AreEqual(GestureMath.MinScale, GestureMath.WheelScale(1f, -100f), 1e-4f);
        }

        [Test]
        public void TapThreshold()
        {
            Assert.IsTrue(GestureMath.IsTap(Vector2.zero, new Vector2(5f, 5f), 12f));
            Assert.IsFalse(GestureMath.IsTap(Vector2.zero, new Vector2(20f, 0f), 12f));
        }

        [Test]
        public void TwistCounterClockwiseIsPositive()
        {
            float angle = GestureMath.TwistDegrees(Vector2.zero, Vector2.right, Vector2.zero, Vector2.up);
            Assert.AreEqual(90f, angle, 1e-3f);
        }
    }

    public class OverlayMathTests
    {
        [Test]
        public void YawOfIdentityIsZero()
        {
            Assert.AreEqual(0f, OverlayMath.Yaw(Quaternion.identity), 1e-3f);
        }

        [Test]
        public void YawOfQuarterTurn()
        {
            Assert.AreEqual(90f, OverlayMath.Yaw(Quaternion.Euler(0f, 90f, 0f)), 1e-3f);
        }

        [Test]
        public void YawWhenLookingDownUsesUpVector()
        {
            Assert.AreEqual(90f, OverlayMath.Yaw(Quaternion.Euler(0f, 90f, 0f) * Quaternion.Euler(90f, 0f, 0f)), 1e-3f);
        }

        [Test]
        public void FlatDeviceLooksDown()
        {
            // 端末を画面を上にして水平に置くと attitude は単位回転になり、カメラは真下を向く
            Vector3 forward = OverlayMath.AttitudeToCameraRotation(Quaternion.identity) * Vector3.forward;
            Assert.That(Vector3.Dot(forward, Vector3.down), Is.GreaterThan(0.999f));
        }

        [Test]
        public void CoverLandscapeTextureInPortraitViewRotated()
        {
            // 縦長の画面に、90 度回転した 1280x720 の映像を覆う
            Vector2 scale = OverlayMath.CoverScale(9f, 16f, 1280, 720, 90, false);
            // 表示上の幅 = scale.y、高さ = scale.x
            Assert.That(scale.y, Is.GreaterThanOrEqualTo(9f - 1e-3f));
            Assert.That(scale.x, Is.GreaterThanOrEqualTo(16f - 1e-3f));
            Assert.AreEqual(1280f / 720f, scale.x / scale.y, 1e-3f);
        }

        [Test]
        public void CoverWithoutRotationKeepsAspectAndMirror()
        {
            Vector2 scale = OverlayMath.CoverScale(16f, 9f, 640, 480, 0, true);
            Assert.That(scale.x, Is.GreaterThanOrEqualTo(16f - 1e-3f));
            Assert.That(-scale.y, Is.GreaterThanOrEqualTo(9f - 1e-3f));
            Assert.AreEqual(640f / 480f, scale.x / -scale.y, 1e-3f);
        }

        [Test]
        public void CoverRejectsInvalidInput()
        {
            Assert.AreEqual(Vector2.one, OverlayMath.CoverScale(0f, 1f, 640, 480, 0, false));
        }
    }

    public class UiTextTests
    {
        [TearDown]
        public void Reset()
        {
            UiText.UseEnglish = false;
        }

        [Test]
        public void PicksByLanguage()
        {
            Assert.AreEqual("あ", UiText.Pick("あ", "a"));
            UiText.UseEnglish = true;
            Assert.AreEqual("a", UiText.Pick("あ", "a"));
        }
    }

    public class PetBrainTests
    {
        [Test]
        public void StartsIdle()
        {
            Assert.AreEqual(PetState.Idle, new PetBrain(1).State);
        }

        [Test]
        public void PokeReactsThenReturnsToIdle()
        {
            var brain = new PetBrain(1);
            brain.Poke();
            Assert.AreEqual(PetState.React, brain.State);
            brain.Tick(PetBrain.ReactDuration + 0.01f);
            Assert.AreEqual(PetState.Idle, brain.State);
        }

        [Test]
        public void NeverWalksWhenWalkingDisabled()
        {
            var brain = new PetBrain(7) { CanWalk = false };
            for (int i = 0; i < 2000; i++)
            {
                brain.Tick(0.1f);
                Assert.AreNotEqual(PetState.Walk, brain.State);
            }
        }

        [Test]
        public void WalkStopsWhenWalkingBecomesDisabled()
        {
            var brain = new PetBrain(3);
            for (int i = 0; i < 2000 && brain.State != PetState.Walk; i++)
            {
                brain.Tick(0.1f);
            }

            Assert.AreEqual(PetState.Walk, brain.State, "歩行状態に到達しなかった");
            brain.CanWalk = false;
            brain.Tick(0.01f);
            Assert.AreEqual(PetState.Idle, brain.State);
        }

        [Test]
        public void ReachesAllStatesOverTime()
        {
            var brain = new PetBrain(11);
            bool walked = false, sat = false;
            for (int i = 0; i < 5000; i++)
            {
                brain.Tick(0.1f);
                walked |= brain.State == PetState.Walk;
                sat |= brain.State == PetState.Sit;
            }

            Assert.IsTrue(walked && sat);
        }
    }
}
