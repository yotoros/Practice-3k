using Godot;

public partial class Player : CharacterBody2D
{
	[Signal] public delegate void HitEventHandler();
	[Signal] public delegate void HealthChangedEventHandler(int health);

	[Export] public int MaxHealth = 100;
	[Export] public float ShotCooldown = 0.25f;
	public int Health { get; private set; } = 100;
	private float _invulnerable;

	[Export] public float Speed = 300f;
	[Export] public Vector2 Margin = new(24, 24);

	private AnimatedSprite2D _sprite;
	private CollisionShape2D _shape;

	public override void _Ready()
	{
		_sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		_shape = GetNode<CollisionShape2D>("CollisionShape2D");
		AddToGroup("player");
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
				TakeDamage(20);
				break;
			}
		}

		if (_invulnerable > 0f)
			_invulnerable -= (float)delta;
		bool blink = _invulnerable > 0f && (int)(_invulnerable * 12f) % 2 == 0;
		Modulate = blink ? new Color(1f, 0.35f, 0.35f) : Colors.White;
	}

	public void TakeDamage(int amount)
	{
		if (!Visible || _invulnerable > 0f)
			return;

		_invulnerable = 1f;
		SetHealth(Health - amount);
		Fx.Burst(GetParent(), Position, Colors.Crimson);
		if (Health <= 0)
			Die();
	}

	public void Heal(int amount) => SetHealth(Health + amount);

	private void SetHealth(int value)
	{
		Health = Mathf.Clamp(value, 0, MaxHealth);
		EmitSignal(SignalName.HealthChanged, Health);
	}

	public void Start(Vector2 pos)
	{
		Position = pos;
		Velocity = Vector2.Zero;
		Show();
		_invulnerable = 1f;
		SetHealth(MaxHealth);
		_shape.SetDeferred(CollisionShape2D.PropertyName.Disabled, false);
	}

	private void Die()
	{
		Hide();
		EmitSignal(SignalName.Hit);
		_shape.SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
	}
}
