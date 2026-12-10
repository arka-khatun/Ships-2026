using Godot;

namespace GA.Ships
{
    /// <summary>
    /// Slows the ship down to a stop using the ship's deceleration.
    /// </summary>
    [GlobalClass]
    public partial class StopMovingAction : AIActionBase
    {
        [Export] private float _decelerationMultiplier = 1.0f;

        public override void Act(EnemyShip ship, float deltaTime = 0)
        {
            if (ship == null || ship.ShipData == null)
            {
                return;
            }

            Vector3 velocity = ship.Velocity;
            Vector3 xzVelocity = new Vector3(velocity.X, 0, velocity.Z);

            // Clamped so a long frame can't overshoot past zero.
            float weight = Mathf.Clamp(ship.ShipData.Deceleration * _decelerationMultiplier * deltaTime, 0.0f, 1.0f);
            xzVelocity = xzVelocity.Lerp(Vector3.Zero, weight);

            velocity.X = xzVelocity.X;
            velocity.Z = xzVelocity.Z;

            ship.Velocity = velocity;
            ship.MoveAndSlide();
        }
    }
}