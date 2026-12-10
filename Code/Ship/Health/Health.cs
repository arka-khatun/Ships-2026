using System;
using Godot;

namespace GA.Ships
{
    /// <summary>
    /// Hit points of a ship. Add it as a child of the ship. The same node works for the player and the pirates.
    /// </summary>
    [GlobalClass]
    public partial class Health : Node
    {
        [Signal] public delegate void HealthChangedEventHandler(int currentHealth, int maxHealth);
        [Signal] public delegate void DiedEventHandler();

        [Export(PropertyHint.Range, "1, 1000, 1")] public int MaxHealth { get; private set; } = 100;

        public int CurrentHealth { get; private set; } = 0;
        public bool IsAlive => CurrentHealth > 0;

        /// <summary>
        /// Current health between 0 and 1.
        /// </summary>
        public float Percentage => MaxHealth > 0 ? (float)CurrentHealth / MaxHealth : 0.0f;

        private bool _isInitialized = false;

        public override void _EnterTree()
        {
            // Set here and not in _Ready: _EnterTree runs for the whole scene before any _Ready,
            // so a health bar reads the correct value in its own _Ready.
            if (!_isInitialized)
            {
                CurrentHealth = MaxHealth;
                _isInitialized = true;
            }
        }

        public void TakeDamage(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), amount, "Damage cannot be negative.");
            }

            if (!IsAlive || amount == 0)
            {
                return;
            }

            CurrentHealth = Math.Max(CurrentHealth - amount, 0);
            EmitSignal(SignalName.HealthChanged, CurrentHealth, MaxHealth);

            if (!IsAlive)
            {
                EmitSignal(SignalName.Died);
            }
        }
    }
}