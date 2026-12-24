using Godot;

public partial class EnemyStanding : CharacterBody2D
{
	[Export] public float SightRange = 200f;
	[Export(PropertyHint.Range, "10,180")] public float FovDeg = 100f;
	[Export] public int Damage = 10;
	[Export] public float ChaseSpeed = 90f;
	[Export] public float AttackRange = 46f;

	public IdleState Idle { get; private set; }
	public ChaseState Chase { get; private set; }
	public AttackState Attack { get; private set; }
	public Vector2 Home { get; private set; }

	private GuardState _current;
	private Sprite2D _sprite;
	private Vector2 _forward = Vector2.Down;

	public override void _Ready()
	{
		_sprite = GetNode<Sprite2D>("Sprite2D");
		Home = GlobalPosition;
		Idle = new IdleState(this);
		Chase = new ChaseState(this);
		Attack = new AttackState(this);
		_current = Idle;
		_current.Enter();
	}

	// Все переходы идут через одну функцию
	public void ChangeState(GuardState next)
	{
		if (next == _current)
			return;
		GD.Print($"Страж: {_current.GetType().Name} -> {next.GetType().Name}");
		_current.Exit();
		_current = next;
		_current.Enter();
	}

	public void Face(Vector2 direction)
	{
		if (direction.LengthSquared() < 0.001f)
			return;
		_forward = direction.Normalized();
		// Спрайт по умолчанию смотрит вниз, поэтому вычитаем четверть оборота
		_sprite.Rotation = direction.Angle() - Mathf.Pi / 2f;
	}

	// Расстояние и dot: цель видна только в конусе перед врагом
	public bool CanSee(Node2D target)
	{
		Vector2 to = target.GlobalPosition - GlobalPosition;
		float length = to.Length();
		if (length > SightRange || length < 0.001f)
			return false;
		float dot = _forward.Dot(to / length);
		return dot >= Mathf.Cos(Mathf.DegToRad(FovDeg * 0.5f));
	}

	public override void _PhysicsProcess(double delta)
	{
		if (GetTree().GetFirstNodeInGroup("player") is Player player)
			_current.Update(player, (float)delta);
		QueueRedraw();
	}

	public override void _Draw()
	{
		float half = Mathf.DegToRad(FovDeg * 0.5f);
		float angle = _forward.Angle();
		var color = _current != Idle ? new Color(1f, 0.3f, 0.3f, 0.18f) : new Color(1f, 0.9f, 0.3f, 0.10f);
		var points = new Vector2[18];
		for (int i = 0; i < 17; i++)
			points[i + 1] = Vector2.FromAngle(angle - half + 2f * half * i / 16f) * SightRange;
		DrawColoredPolygon(points, color);
	}
}
