using Godot;

// Плавное следование: экспоненциальное сглаживание не зависит от FPS
public partial class FollowCamera : Camera2D
{
	[Export] public float Stiffness = 8f;

	private Node2D _target;

	public override void _Ready()
	{
		_target = GetParent<Node2D>();
		TopLevel = true;
		GlobalPosition = _target.GlobalPosition;
	}

	public override void _Process(double delta)
	{
		float t = 1f - Mathf.Exp(-Stiffness * (float)delta);
		GlobalPosition = GlobalPosition.Lerp(_target.GlobalPosition, t);
	}
}
