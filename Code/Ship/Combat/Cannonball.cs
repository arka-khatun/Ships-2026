using Godot;

namespace GA.Ships
{
	/// <summary>
	/// A pooled cannonball. Flies in a straight line, damages the ship it hits and returns
	/// itself to its pool when it hits something or when its lifetime runs out.
	/// </summary>
	public partial class Cannonball : Area3D
	{
		[Export] private float _speed = 25.0f;

		/// <summary>
		/// Seconds before a cannonball that hit nothing is returned to the pool.
		/// Speed * lifetime is the maximum range.
		/// </summary>
		[Export] private float _lifetime = 2.0f;

		[Export] private int _damage = 20;

		private Vector3 _velocity = Vector3.Zero;
		private float _timeLeft = 0.0f;
		private ShipBase _shooter = null;
		private IPool<Cannonball> _pool = null;

		// Guards against a second hit before the deferred Monitoring = false takes effect.
		private bool _isActive = false;

		public override void _EnterTree()
		{
			BodyEntered += OnBodyEntered;
		}

		public override void _ExitTree()
		{
			BodyEntered -= OnBodyEntered;
		}

		/// <summary>
		/// Starts the flight. Called by the cannons right after the cannonball is taken from the pool.
		/// </summary>
		public void Launch(Vector3 position, Vector3 direction, ShipBase shooter, IPool<Cannonball> pool)
		{
			GlobalPosition = position;
			_velocity = direction.Normalized() * _speed;
			_timeLeft = _lifetime;
			_shooter = shooter;
			_pool = pool;

			Activate();
		}

		public void Activate()
		{
			_isActive = true;
			Visible = true;
			SetPhysicsProcess(true);

			// Monitoring can't be changed while the physics engine is sending collision signals.
			SetDeferred(Area3D.PropertyName.Monitoring, true);
		}

		public void Deactivate()
		{
			_isActive = false;
			Visible = false;
			SetPhysicsProcess(false);
			SetDeferred(Area3D.PropertyName.Monitoring, false);
		}

		public override void _PhysicsProcess(double delta)
		{
			if (!_isActive)
			{
				return;
			}

			float deltaTime = (float)delta;
			GlobalPosition += _velocity * deltaTime;

			_timeLeft -= deltaTime;
			if (_timeLeft <= 0.0f)
			{
				// Missed everything.
				Despawn();
			}
		}

		private void OnBodyEntered(Node3D body)
		{
			if (!_isActive || body == _shooter)
			{
				return;
			}

			if (body is ShipBase ship)
			{
				GD.Print($"Cannonball from {_shooter?.Name} hit {ship.Name}.");

				if (!IsFriendlyFire(ship))
				{
					ship.Health?.TakeDamage(_damage);
				}
			}

			// Any other body is level geometry, for example an island.
			Despawn();
		}

		/// <summary>
		/// Pirates don't damage other pirates.
		/// </summary>
		private bool IsFriendlyFire(ShipBase target)
		{
			return _shooter is EnemyShip && target is EnemyShip;
		}

		private void Despawn()
		{
			if (_pool == null || !_pool.Return(this))
			{
				// Not from a pool (or the pool is gone). Just switch it off.
				Deactivate();
			}
		}
	}
}