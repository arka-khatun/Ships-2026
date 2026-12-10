using Godot;

namespace GA.Ships
{
	/// <summary>
	/// Turns the ship so that the cannons on one side point at the target.
	/// The side whose cannons are closer to pointing at the target is chosen, so the turn is the
	/// shortest one. Stores the chosen side and the remaining angle in the ship for FireCannonsAction.
	/// </summary>
	[GlobalClass]
	public partial class AimCannonsAction : AIActionBase
	{
		private const float MinDistanceSqr = 0.1f;

		[Export] private float _turnSpeedMultiplier = 1.0f;

		public override void Act(EnemyShip ship, float deltaTime = 0)
		{
			if (ship == null)
			{
				return;
			}

			// Not aimed until this frame's aiming has been done.
			ship.AimError = float.MaxValue;

			if (ship.ShipData == null || ship.Cannons == null || ship.Target == null)
			{
				return;
			}

			Vector3 toTarget = ship.Target.TargetPosition - ship.GlobalPosition;
			toTarget.Y = 0;
			if (toTarget.LengthSquared() < MinDistanceSqr)
			{
				return;
			}

			// 1. The angle between each side's cannons and the target (alpha and beta in the picture).
			Vector3 rightDirection = ship.Cannons.GetFiringDirection(CannonSide.Right);
			Vector3 leftDirection = ship.Cannons.GetFiringDirection(CannonSide.Left);
			float rightAngle = rightDirection.AngleTo(toTarget);
			float leftAngle = leftDirection.AngleTo(toTarget);

			// 2. Use the side with the smaller angle. It needs the shorter turn.
			CannonSide side = rightAngle <= leftAngle ? CannonSide.Right : CannonSide.Left;
			Vector3 cannonDirection = side == CannonSide.Right ? rightDirection : leftDirection;

			// 3. Turn toward the target, but no faster than the ship can turn.
			// The signed angle tells which way to turn: positive is counter-clockwise seen from above.
			float angleToTarget = cannonDirection.SignedAngleTo(toTarget, Vector3.Up);
			float maxTurn = Mathf.DegToRad(ship.ShipData.RotationSpeed * _turnSpeedMultiplier * deltaTime);
			float turnAmount = Mathf.Clamp(angleToTarget, -maxTurn, maxTurn);

			ship.RotateY(turnAmount);

			ship.AimSide = side;
			ship.AimError = Mathf.Abs(angleToTarget - turnAmount);
		}
	}
}