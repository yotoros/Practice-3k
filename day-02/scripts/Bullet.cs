using Godot;

public partial class Bullet : CharacterBody2D
{
	[Export] public float Speed = 500f;

	public void Reset(Vector2 pos, Vector2 dir)
	{
		Position = pos;
		Velocity = dir.Normalized() * Speed;
	}

	public override void _PhysicsProcess(double delta)
	{
		MoveAndSlide();
		if (!GetViewportRect().HasPoint(Position))
			GetParent<BulletPool>().Return(this);
	}
}
