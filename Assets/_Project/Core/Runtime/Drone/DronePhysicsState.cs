using UnityEngine;

public readonly struct DronePhysicsState
{
    public readonly Vector3 Position;
    public readonly Quaternion Rotation;
    public readonly Vector3 LinearVelocity;
    public readonly Vector3 AngularVelocity;

    public DronePhysicsState(Vector3 position, Quaternion rotation, Vector3 linearVelocity, Vector3 angularVelocity)
    {
        Position = position;
        Rotation = rotation;
        LinearVelocity = linearVelocity;
        AngularVelocity = angularVelocity;
    }
}
