using Godot;

public partial class EnemyPatrol : CharacterBody2D
{
	[Export] public float Speed = 110f;

	private PathFollow2D _follow;
	private float _direction = 1f;

	public override void _Ready()
	{
		_follow = GetParent<PathFollow2D>();
	}

	public override void _PhysicsProcess(double delta)
	{
		_follow.Progress += Speed * _direction * (float)delta;
		if (_follow.ProgressRatio >= 1f) _direction = -1f;
		else if (_follow.ProgressRatio <= 0f) _direction = 1f;

		foreach (var body in GetNode<Area2D>("AttackZone").GetOverlappingBodies())
			if (body is Player player)
				player.TakeDamage(10);
	}
}
