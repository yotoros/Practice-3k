using Godot;

public partial class Spikes : Area2D
{
	public override void _PhysicsProcess(double delta)
	{
		foreach (var body in GetOverlappingBodies())
			if (body is Player player)
				player.TakeDamage(20);
	}
}
