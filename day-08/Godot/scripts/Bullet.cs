using Godot;

public partial class Bullet : CharacterBody2D
{
	[Signal] public delegate void HitEnemyEventHandler();

	[Export] public float Speed = 500f;

	public void Reset(Vector2 pos, Vector2 dir)
	{
		Position = pos;
		Velocity = dir.Normalized() * Speed;
	}

	public override void _PhysicsProcess(double delta)
	{
		var hit = MoveAndCollide(Velocity * (float)delta);
		if (hit != null)
		{
			if (hit.GetCollider() is Enemy enemy)
			{
				Fx.Burst(GetParent().GetParent(), enemy.Position, Colors.MediumPurple);
				enemy.Respawn();
				EmitSignal(SignalName.HitEnemy);
			}
			GetParent<BulletPool>().Return(this);
		}
		else if (!GetViewportRect().HasPoint(Position))
			GetParent<BulletPool>().Return(this);
	}
}
