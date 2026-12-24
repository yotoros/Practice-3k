using Godot;

public class AttackState : GuardState
{
	private float _windup;

	public AttackState(EnemyStanding guard) : base(guard) { }

	public override void Enter()
	{
		// Замах перед ударом даёт игроку время уйти
		_windup = 0.35f;
		Guard.Velocity = Vector2.Zero;
		Guard.Scale = new Vector2(1.2f, 1.2f);
	}

	public override void Exit() => Guard.Scale = Vector2.One;

	public override void Update(Player player, float delta)
	{
		Vector2 to = player.GlobalPosition - Guard.GlobalPosition;
		if (!player.Visible || to.Length() > Guard.AttackRange + 8f)
		{
			Guard.ChangeState(Guard.Chase);
			return;
		}
		Guard.Face(to);
		_windup -= delta;
		if (_windup <= 0f)
		{
			player.TakeDamage(Guard.Damage);
			_windup = 0.9f;
		}
	}
}
