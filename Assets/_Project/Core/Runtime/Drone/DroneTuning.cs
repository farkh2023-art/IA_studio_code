public readonly struct DroneTuning
{
    public readonly float Mass;
    public readonly float MaxThrust;
    public readonly float TorqueStrength;
    public readonly float LinearDrag;
    public readonly float AngularDrag;
    public readonly float GravityMultiplier;

    public DroneTuning(float mass, float maxThrust, float torqueStrength, float linearDrag, float angularDrag, float gravityMultiplier)
    {
        Mass = mass;
        MaxThrust = maxThrust;
        TorqueStrength = torqueStrength;
        LinearDrag = linearDrag;
        AngularDrag = angularDrag;
        GravityMultiplier = gravityMultiplier;
    }
}
