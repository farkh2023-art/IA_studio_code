// Assets/_Project/Core/Runtime/Drone/DroneInputFrame.cs
public readonly struct DroneInputFrame
{
    public readonly float Throttle, Pitch, Roll, Yaw;
    public readonly bool Boost;

    public DroneInputFrame(float throttle, float pitch, float roll, float yaw, bool boost)
    {
        Throttle = throttle; Pitch = pitch; Roll = roll; Yaw = yaw; Boost = boost;
    }
}

// Assets/_Project/Core/Runtime/Drone/DroneTelemetry.cs
public readonly struct DroneTelemetry
{
    public readonly Vector3 Position;
    public readonly Quaternion Rotation;
    public readonly Vector3 Velocity;
    public readonly float Speed;

    public DroneTelemetry(Vector3 pos, Quaternion rot, Vector3 vel)
    {
        Position = pos; Rotation = rot; Velocity = vel;
        Speed = vel.magnitude;
    }
}