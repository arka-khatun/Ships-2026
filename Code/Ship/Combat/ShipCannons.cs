using Godot;

namespace GA.Ships
{
	/// <summary>
	/// The side of the ship a cannon is on.
	/// </summary>
	public enum CannonSide
	{
		Left,
		Right
	}

	/// <summary>
	/// The cannons on both sides of a ship. Fires pooled cannonballs and handles the reload time.
	/// Works for any ship. Added as a child of the ship and assigned as one Marker3D per side.
	/// </summary>
	[GlobalClass]
	public partial class ShipCannons : Node3D
	{
		[Export] private PackedScene _cannonballScene = null;

		/// <summary>
		/// Muzzle of the left cannons. The ship's forward is +Z, so the left side is +X.
		/// </summary>
		[Export] private Node3D _leftCannon = null;

		/// <summary>
		/// Muzzle of the right cannons. The ship's forward is +Z, so the right side is -X.
		/// </summary>
		[Export] private Node3D _rightCannon = null;

		[Export(PropertyHint.Range, "0, 20, 1")] private int _poolCapacity = 3;
		[Export] private bool _poolCanGrow = true;

		/// <summary>
		/// The time between two shots, in seconds.
		/// </summary>
		[Export(PropertyHint.Range, "0.1, 10, 0.1, suffix:s")] private float _reloadTime = 2.0f;

		/// <summary>
		/// A random amount of up to +/- this many seconds is added to each reload time
		/// to make the shooting less predictable.
		/// </summary>
		[Export(PropertyHint.Range, "0, 5, 0.1, suffix:s")] private float _reloadTimeRandomness = 0.5f;

		private const float MinReloadTime = 0.1f;

		private ShipBase _ship = null;
		private CannonballPool _pool = null;

		/// <summary>
		/// Seconds until the cannons can fire again.
		/// </summary>
		public float ReloadTimeLeft { get; private set; } = 0.0f;

		public bool IsReloaded => ReloadTimeLeft <= 0.0f;

		// Directions and positions are measured from the ship. Falls back to this node if
		// the cannons are not inside a ship.
		private Node3D ShipNode => (Node3D)_ship ?? this;

		public override void _Ready()
		{
			_ship = FindShip();
			if (_ship == null)
			{
				GD.PushError($"{Name}: ShipCannons must be a child of a ship.");
			}

			if (_cannonballScene == null)
			{
				GD.PushError($"{Name}: Cannonball scene is not assigned.");
			}

			if (_leftCannon == null || _rightCannon == null)
			{
				GD.PushError($"{Name}: Assign a muzzle marker for both the left and the right cannons.");
			}
			else if (GetSideSign(_leftCannon) == GetSideSign(_rightCannon))
			{
				GD.PushWarning($"{Name}: Both cannon markers are on the same side of the ship.");
			}
		}

		public override void _ExitTree()
		{
			// Frees all cannonballs, including the ones that are still flying.
			_pool?.Dispose();
			_pool = null;
		}

		public override void _Process(double delta)
		{
			if (ReloadTimeLeft > 0.0f)
			{
				ReloadTimeLeft = Mathf.Max(ReloadTimeLeft - (float)delta, 0.0f);
			}
		}

		/// <summary>
		/// The horizontal direction the cannons on the given side shoot to.
		/// The cannons point straight out from the side, perpendicular to the ship's forward direction.
		/// </summary>
		public Vector3 GetFiringDirection(CannonSide side)
		{
			Node3D cannon = GetCannon(side);
			float sign = cannon != null
				? GetSideSign(cannon)
				: side == CannonSide.Left ? 1.0f : -1.0f; // No marker: use the +X = left convention.

			return GetSideAxis() * sign;
		}

		/// <summary>
		/// Fires one cannonball from the given side, if the cannons are reloaded.
		/// </summary>
		/// <returns><c>True</c> if a cannonball was fired; <c>false</c> otherwise.</returns>
		public bool Fire(CannonSide side)
		{
			Node3D cannon = GetCannon(side);
			if (!IsReloaded || cannon == null || _cannonballScene == null)
			{
				return false;
			}

			_pool ??= new CannonballPool(_cannonballScene, _poolCapacity, _poolCanGrow, this);

			Cannonball cannonball = _pool.Get();
			if (cannonball == null)
			{
				// The pool is empty and it is not allowed to grow.
				return false;
			}

			cannonball.Launch(cannon.GlobalPosition, GetFiringDirection(side), _ship, _pool);
			ReloadTimeLeft = GetNextReloadTime();
			return true;
		}

		private Node3D GetCannon(CannonSide side)
		{
			return side == CannonSide.Left ? _leftCannon : _rightCannon;
		}

		/// <summary>
		/// The ship's local X axis flattened to the water plane.
		/// </summary>
		private Vector3 GetSideAxis()
		{
			Vector3 sideAxis = ShipNode.GlobalBasis.X;
			sideAxis.Y = 0.0f;
			return sideAxis.Normalized();
		}

		/// <summary>
		/// +1 if the cannon is on the ship's +X side, -1 if it is on the -X side.
		/// The side is read from the marker's position, so the marker's rotation doesn't matter.
		/// </summary>
		private float GetSideSign(Node3D cannon)
		{
			Vector3 fromShip = cannon.GlobalPosition - ShipNode.GlobalPosition;
			return fromShip.Dot(GetSideAxis()) >= 0.0f ? 1.0f : -1.0f;
		}

		private float GetNextReloadTime()
		{
			float randomOffset = (float)GD.RandRange(-_reloadTimeRandomness, _reloadTimeRandomness);
			return Mathf.Max(_reloadTime + randomOffset, MinReloadTime);
		}

		private ShipBase FindShip()
		{
			for (Node node = GetParent(); node != null; node = node.GetParent())
			{
				if (node is ShipBase ship)
				{
					return ship;
				}
			}

			return null;
		}
	}
}