using GA.Common;
using Godot;

namespace GA.Ships
{
	/// <summary>
	/// A health bar that floats above a ship and always faces the camera.
	/// The fill shrinks from right to left and changes colour from green to yellow to red.
	/// Works for any ship: add it as a child of the ship and move it above the ship.
	/// If Health is not assigned, the first Health node under the parent is used.
	/// </summary>
	[GlobalClass]
	public partial class HealthBar : Node3D
	{
		[Export] private Health _health = null;
		[Export] private Vector2 _size = new Vector2(2.5f, 0.3f);
		[Export] private Color _fullColor = new Color(0.2f, 0.85f, 0.2f);
		[Export] private Color _halfColor = new Color(0.95f, 0.8f, 0.1f);
		[Export] private Color _lowColor = new Color(0.9f, 0.15f, 0.1f);
		[Export] private Color _backgroundColor = new Color(0.0f, 0.0f, 0.0f, 0.6f);
		[Export] private bool _hideWhenDead = true;

		private QuadMesh _fillMesh = null;
		private StandardMaterial3D _fillMaterial = null;
		private MeshInstance3D _fill = null;

		public override void _Ready()
		{
			_health ??= GetParent()?.GetNode<Health>(recursive: true);
			if (_health == null)
			{
				GD.PushError($"{Name}: No Health node found for the health bar.");
				return;
			}

			CreateQuad("Background", new QuadMesh { Size = _size }, CreateMaterial(_backgroundColor, 0));

			_fillMesh = new QuadMesh();
			_fillMaterial = CreateMaterial(_fullColor, 1);
			_fill = CreateQuad("Fill", _fillMesh, _fillMaterial);

			_health.HealthChanged += OnHealthChanged;
			_health.Died += OnDied;

			UpdateBar();
		}

		public override void _ExitTree()
		{
			if (_health != null && IsInstanceValid(_health))
			{
				_health.HealthChanged -= OnHealthChanged;
				_health.Died -= OnDied;
			}
		}

		private void OnHealthChanged(int currentHealth, int maxHealth)
		{
			UpdateBar();
		}

		private void OnDied()
		{
			if (_hideWhenDead)
			{
				Visible = false;
			}
		}

		private void UpdateBar()
		{
			float percentage = Mathf.Clamp(_health.Percentage, 0.0f, 1.0f);
			float fillWidth = _size.X * percentage;

			_fill.Visible = percentage > 0.0f;
			_fillMesh.Size = new Vector2(fillWidth, _size.Y);

			// Keep the left edge in place: move the quad left by half of the missing width.
			// The offset is in mesh space, so it stays horizontal on screen even though the bar faces the camera.
			_fillMesh.CenterOffset = new Vector3(-(_size.X - fillWidth) * 0.5f, 0.0f, 0.0f);

			_fillMaterial.AlbedoColor = GetColor(percentage);
		}

		private Color GetColor(float percentage)
		{
			return percentage >= 0.5f
				? _halfColor.Lerp(_fullColor, (percentage - 0.5f) * 2.0f)
				: _lowColor.Lerp(_halfColor, percentage * 2.0f);
		}

		private MeshInstance3D CreateQuad(string name, Mesh mesh, Material material)
		{
			MeshInstance3D quad = new MeshInstance3D
			{
				Name = name,
				Mesh = mesh,
				MaterialOverride = material,
				CastShadow = GeometryInstance3D.ShadowCastingSetting.Off
			};

			AddChild(quad);
			return quad;
		}

		/// <param name="renderPriority">Higher is drawn on top. The fill must be drawn over the background.</param>
		private static StandardMaterial3D CreateMaterial(Color color, int renderPriority)
		{
			return new StandardMaterial3D
			{
				AlbedoColor = color,
				ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
				BillboardMode = BaseMaterial3D.BillboardModeEnum.Enabled,
				Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
				NoDepthTest = true,
				RenderPriority = renderPriority,
				CullMode = BaseMaterial3D.CullModeEnum.Disabled
			};
		}
	}
}