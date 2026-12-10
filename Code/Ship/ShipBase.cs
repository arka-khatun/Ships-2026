using GA.Common;
using Godot;

namespace GA.Ships
{
	public abstract partial class ShipBase : CharacterBody3D
	{
		[Export] private ShipData _shipData = null;
		public ShipData ShipData => _shipData;
		
		/// <summary>
		/// The ship's Health node, or null if the ship has none.
		/// </summary>
		public Health Health { get; private set; } = null;

		/// <summary>
		/// The ship's cannons, or null if the ship has none.
		/// </summary>
		public ShipCannons Cannons { get; private set; } = null;

		/// <summary>
		/// A ship without a Health node can't be destroyed, so it is always alive.
		/// </summary>
		public bool IsAlive => Health == null || Health.IsAlive;

		public override void _Ready()
		{
			Health = this.GetNode<Health>();
			Cannons = this.GetNode<ShipCannons>();

			if (Health != null)
			{
				Health.Died += OnDied;
			}
		}

		/// <summary>
		/// Called once when the ship's health reaches zero.
		/// </summary>
		protected virtual void OnDied()
		{
		}
	}
}