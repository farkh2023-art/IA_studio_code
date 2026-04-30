using NUnit.Framework;
using UnityEngine;

public class SimplifiedFlightModelTests
{
    // Mass=1, MaxThrust=20 → hover throttle = 9.81/20 ≈ 0.49
    static readonly DroneTuning Tuning = new DroneTuning(
        mass: 1f,
        maxThrust: 20f,
        torqueStrength: 5f,
        linearDrag: 0.1f,
        angularDrag: 2f,
        gravityMultiplier: 1f
    );

    static DronePhysicsState AtRest => new DronePhysicsState(
        Vector3.zero, Quaternion.identity, Vector3.zero, Vector3.zero
    );

    readonly SimplifiedFlightModel model = new SimplifiedFlightModel();

    [Test]
    public void ZeroThrottle_DroneAcceleratesDownward()
    {
        var input = new DroneInputFrame(0f, 0f, 0f, 0f, false);
        var state = AtRest; var tuning = Tuning;
        var result = model.Step(in state, in input, in tuning, 0.1f);

        Assert.Less(result.LinearVelocity.y, 0f, "Gravity should pull the drone down");
    }

    [Test]
    public void FullThrottle_DroneAcceleratesUpward()
    {
        var input = new DroneInputFrame(1f, 0f, 0f, 0f, false);
        var state = AtRest; var tuning = Tuning;
        var result = model.Step(in state, in input, in tuning, 0.1f);

        Assert.Greater(result.LinearVelocity.y, 0f, "Full throttle should lift the drone");
    }

    [Test]
    public void HoverThrottle_VerticalVelocityStaysNearZero()
    {
        float hoverThrottle = Tuning.Mass * 9.81f * Tuning.GravityMultiplier / Tuning.MaxThrust;
        var input = new DroneInputFrame(hoverThrottle, 0f, 0f, 0f, false);
        var state = AtRest; var tuning = Tuning;
        var result = model.Step(in state, in input, in tuning, 0.02f);

        Assert.That(result.LinearVelocity.y, Is.EqualTo(0f).Within(0.01f), "Hover throttle should cancel gravity");
    }

    [Test]
    public void YawInput_ProducesAngularVelocityAroundY()
    {
        var input = new DroneInputFrame(0f, 0f, 0f, 1f, false);
        var state = AtRest; var tuning = Tuning;
        var result = model.Step(in state, in input, in tuning, 0.1f);

        Assert.Greater(result.AngularVelocity.y, 0f, "Positive yaw should rotate around Y");
    }

    [Test]
    public void PitchInput_ProducesAngularVelocityAroundX()
    {
        var input = new DroneInputFrame(0f, 1f, 0f, 0f, false);
        var state = AtRest; var tuning = Tuning;
        var result = model.Step(in state, in input, in tuning, 0.1f);

        Assert.Greater(result.AngularVelocity.x, 0f, "Positive pitch should rotate around X");
    }

    [Test]
    public void NoLateralInput_NoDrift()
    {
        var input = new DroneInputFrame(0f, 0f, 0f, 0f, false);
        var state = AtRest; var tuning = Tuning;
        var result = model.Step(in state, in input, in tuning, 0.1f);

        Assert.That(result.LinearVelocity.x, Is.EqualTo(0f).Within(0.0001f), "No lateral drift on X");
        Assert.That(result.LinearVelocity.z, Is.EqualTo(0f).Within(0.0001f), "No lateral drift on Z");
    }

    [Test]
    public void Step_IsDeterministic()
    {
        var input = new DroneInputFrame(0.5f, 0.2f, -0.1f, 0.3f, false);
        var state = AtRest; var tuning = Tuning;
        var r1 = model.Step(in state, in input, in tuning, 0.02f);
        var r2 = model.Step(in state, in input, in tuning, 0.02f);

        Assert.That(r1.Position,        Is.EqualTo(r2.Position));
        Assert.That(r1.LinearVelocity,  Is.EqualTo(r2.LinearVelocity));
        Assert.That(r1.AngularVelocity, Is.EqualTo(r2.AngularVelocity));
    }
}
