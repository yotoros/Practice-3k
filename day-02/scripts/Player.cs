using Godot;

public partial class Player : CharacterBody2D
{
	[Signal] public delegate void HitEventHandler();

	[Export] public float Speed = 300f;
	[Export] public Vector2 Margin = new(24, 24);

	private AnimatedSprite2D _sprite;
	private CollisionShape2D _shape;

	public override void _Ready()
	{
		_sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		_shape = GetNode<CollisionShape2D>("CollisionShape2D");
		Hide();
		_shape.SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
	}

	public override void _PhysicsProcess(double delta)
	{
		if (!Visible) return;

		Vector2 input = Input.GetVector("move_left", "move_right", "move_up", "move_down");
		Velocity = input * Speed;
		MoveAndSlide();

		Position = Position.Clamp(Margin, GetViewportRect().Size - Margin);

		if (input.X != 0) _sprite.FlipH = input.X < 0;
		_sprite.Play(input == Vector2.Zero ? "idle" : "run");

		for (int i = 0; i < GetSlideCollisionCount(); i++)
		{
			if (GetSlideCollision(i).GetCollider() is Enemy)
			{
				OnHit();
				break;
			}
		}
	}

	public void Start(Vector2 pos)
	{
		Position = pos;
		Velocity = Vector2.Zero;
		Show();
		_shape.SetDeferred(CollisionShape2D.PropertyName.Disabled, false);
	}

	private void OnHit()
	{
		Hide();
		EmitSignal(SignalName.Hit);
		_shape.SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
	}
}
