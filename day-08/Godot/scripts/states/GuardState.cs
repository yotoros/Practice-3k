// Базовое состояние стража: Enter и Exit симметричны
public abstract class GuardState
{
	protected readonly EnemyStanding Guard;

	protected GuardState(EnemyStanding guard) => Guard = guard;

	public virtual void Enter() { }
	public virtual void Exit() { }
	public abstract void Update(Player player, float delta);
}
