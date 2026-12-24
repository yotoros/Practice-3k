using Godot;

public static class Fx
{
	public static void Burst(Node parent, Vector2 position, Color color)
	{
		var p = new CpuParticles2D
		{
			Position = position, OneShot = true, Explosiveness = 1f, Amount = 18, Lifetime = 0.5,
			Spread = 180f, InitialVelocityMin = 60f, InitialVelocityMax = 160f,
			ScaleAmountMin = 3f, ScaleAmountMax = 6f, Color = color, ZIndex = 5
		};
		parent.AddChild(p);
		p.Emitting = true;
		p.Finished += p.QueueFree;
	}
}
