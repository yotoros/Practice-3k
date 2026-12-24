using Godot;

public partial class EnemyStanding : CharacterBody2D
{
	private Area2D _zone;

	public override void _Ready()
	{
		_zone = GetNode<Area2D>("AttackZone");
	}

	public override void _PhysicsProcess(double delta)
	{
		foreach (var body in _zone.GetOverlappingBodies())
			if (body is Player player)
				player.TakeDamage(10);
	}
}
