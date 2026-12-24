using Godot;

public class IdleState : GuardState
{
	public IdleState(EnemyStanding guard) : base(guard) { }

	public override void Enter() => Guard.Velocity = Vector2.Zero;

	public override void Update(Player player, float delta)
	{
		if (Guard.CanSee(player))
		{
			Guard.ChangeState(Guard.Chase);
			return;
		}
		// Возвращаемся на пост и снова смотрим вниз
		Vector2 home = Guard.Home - Guard.GlobalPosition;
		Guard.Velocity = home.Length() > 4f ? home.Normalized() * Guard.ChaseSpeed * 0.5f : Vector2.Zero;
		Guard.MoveAndSlide();
		Guard.Face(Vector2.Down);
	}
}
