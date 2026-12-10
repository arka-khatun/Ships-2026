using Godot;

namespace GA.Ships
{
    /// <summary>
    /// Pool for cannonballs. Pool<T> only instantiates the scenes, so this class
    /// adds a cannonball to the scene tree the first time it is used, and switches it
    /// off when it is returned.
    /// </summary>
    public class CannonballPool : Pool<Cannonball>
    {
        private readonly Node _owner = null;

        /// <param name="owner">Any node in the scene tree. Used to find the scene the cannonballs are added to.</param>
        public CannonballPool(PackedScene cannonballScene, int capacity, bool canGrow, Node owner)
            : base(cannonballScene, capacity, canGrow)
        {
            _owner = owner;
        }

        protected override void OnGet(Cannonball item)
        {
            if (!item.IsInsideTree())
            {
                // Added on the level.
                SceneTree tree = _owner.GetTree();
                Node container = tree.CurrentScene ?? tree.Root;
                container.AddChild(item);
            }
        }

        protected override void OnReturn(Cannonball item)
        {
            item.Deactivate();
        }
    }
}