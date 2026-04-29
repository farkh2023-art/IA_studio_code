public interface IFlightModel
{
    DronePhysicsState Step(
        in DronePhysicsState current,
        in DroneInputFrame input,
        in DroneTuning tuning,
        float deltaTime);
}
