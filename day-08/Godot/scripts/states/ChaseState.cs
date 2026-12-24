using Godot;

public class ChaseState : GuardState
{
	public ChaseState(EnemyStanding guard) : base(guard) { }

	public override void Enter() => Guard.Modulate = new Color(1f, 0.75f, 0.75f);
	public override void Exit() => Guard.Modulate = Colors.White;

	public override void Update(Player player, float delta)
	{
		Vector2 to = player.GlobalPosition - Guard.GlobalPosition;
		if (!player.Visible || to.Length() > Guard.SightRange)
		{
			Guard.ChangeState(Guard.Idle);
			return;
		}
		if (to.Length() <= Guard.AttackRange)
		{
			Guard.ChangeState(Guard.Attack);
			return;
		}
		Guard.Face(to);
		Guard.Velocity = to.Normalized() * Guard.ChaseSpeed;
		Guard.MoveAndSlide();
	}
}
