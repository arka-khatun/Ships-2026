using Godot;

namespace GA.Ships
{
    /// <summary>
    /// Fires the cannons on the side chosen by AimCannonsAction once the ship is aimed well enough.
    /// The cannons handle the reload time themselves. Run this after AimCannonsAction.
    /// </summary>
    [GlobalClass]
    public partial class FireCannonsAction : AIActionBase
    {
        /// <summary>
        /// How far off the target the cannons may still point when firing.
        /// </summary>
        [Export(PropertyHint.Range, "0, 45, 0.5, radians_as_degrees")]
        private float _aimTolerance = Mathf.DegToRad(5.0f);

        public override void Act(EnemyShip ship, float deltaTime = 0)
        {
            if (ship == null || ship.Cannons == null)
            {
                return;
            }

            if (ship.AimError > _aimTolerance)
            {
                // Still turning.
                return;
            }

            ship.Cannons.Fire(ship.AimSide);
        }
    }
}