using UnityEngine;

public sealed class SimplifiedFlightModel : IFlightModel
{
    public DronePhysicsState Step(
        in DronePhysicsState current,
        in DroneInputFrame input,
        in DroneTuning tuning,
        float deltaTime)
    {
        // Thrust along local up axis, gravity, linear drag
        Vector3 worldThrust = (current.Rotation * Vector3.up) * (input.Throttle * tuning.MaxThrust);
        Vector3 gravity = Vector3.down * (9.81f * tuning.GravityMultiplier);
        Vector3 dragForce = -current.LinearVelocity * tuning.LinearDrag;
        Vector3 acceleration = (worldThrust + dragForce) / tuning.Mass + gravity;

        Vector3 nextLinearVelocity = current.LinearVelocity + acceleration * deltaTime;
        Vector3 nextPosition = current.Position + nextLinearVelocity * deltaTime;

        // Pitch/Roll/Yaw map directly to angular acceleration (simplified control)
        Vector3 angularInput = new Vector3(input.Pitch, input.Yaw, -input.Roll) * tuning.TorqueStrength;
        Vector3 angularDrag = -current.AngularVelocity * tuning.AngularDrag;
        Vector3 nextAngularVelocity = current.AngularVelocity + (angularInput + angularDrag) * deltaTime;

        Quaternion rotationDelta = Quaternion.Euler(nextAngularVelocity * (deltaTime * Mathf.Rad2Deg));
        Quaternion nextRotation = (current.Rotation * rotationDelta).normalized;

        return new DronePhysicsState(nextPosition, nextRotation, nextLinearVelocity, nextAngularVelocity);
    }
}
