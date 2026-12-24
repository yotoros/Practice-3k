using Godot;

public partial class Bullet : CharacterBody2D
{
	[Signal] public delegate void HitEnemyEventHandler();

	[Export] public float Speed = 500f;
	[Export] public float Lifetime = 1.2f;

	private float _age;

	public void Reset(Vector2 pos, Vector2 dir)
	{
		_age = 0f;
		Position = pos;
		Velocity = dir.Normalized() * Speed;
	}

	public override void _PhysicsProcess(double delta)
	{
		// Таймер жизни: пуля возвращается в пул
		_age += (float)delta;
		if (_age >= Lifetime)
		{
			Release();
			return;
		}

		var hit = MoveAndCollide(Velocity * (float)delta);
		if (hit != null)
		{
			if (hit.GetCollider() is Enemy enemy)
			{
				Fx.Burst(GetParent().GetParent(), enemy.Position, Colors.MediumPurple);
				enemy.Respawn();
				EmitSignal(SignalName.HitEnemy);
			}
			Release();
		}
		else if (!GetViewportRect().HasPoint(Position))
			Release();
	}

	private void Release()
	{
		if (GetParent() is BulletPool pool) pool.Return(this);
		else QueueFree();
	}
}
