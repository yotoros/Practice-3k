using Godot;

public partial class Player : CharacterBody2D
{
	[Export] public float Speed = 300f;
	[Export] public Vector2 Margin = new(24, 24);

	private AnimatedSprite2D _sprite;

	public override void _Ready()
	{
		_sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 input = Input.GetVector("move_left", "move_right", "move_up", "move_down");
		Velocity = input * Speed;
		MoveAndSlide();

		Position = Position.Clamp(Margin, GetViewportRect().Size - Margin);

		if (input.X != 0) _sprite.FlipH = input.X < 0;
		_sprite.Play(input == Vector2.Zero ? "idle" : "run");
	}
}
