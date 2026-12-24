using Godot;

public partial class EnemyStanding : CharacterBody2D
{
	[Export] public float SightRange = 200f;
	[Export(PropertyHint.Range, "10,180")] public float FovDeg = 100f;
	[Export] public int Damage = 10;

	private Area2D _zone;
	private Sprite2D _sprite;
	private Vector2 _forward = Vector2.Down;
	private bool _saw;

	public override void _Ready()
	{
		_zone = GetNode<Area2D>("AttackZone");
		_sprite = GetNode<Sprite2D>("Sprite2D");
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
		if (GetTree().GetFirstNodeInGroup("player") is not Player player)
			return;

		bool sees = player.Visible && CanSee(player);
		if (sees)
		{
			Vector2 to = player.GlobalPosition - GlobalPosition;
			_forward = to.Normalized();
			// Спрайт по умолчанию смотрит вниз, поэтому вычитаем четверть оборота
			_sprite.Rotation = to.Angle() - Mathf.Pi / 2f;
		}

		if (sees != _saw)
		{
			_saw = sees;
			Vector2 to = player.GlobalPosition - GlobalPosition;
			GD.Print($"to={to} dot={_forward.Dot(to.Normalized()):0.00} sees={sees}");
		}

		foreach (var body in _zone.GetOverlappingBodies())
			if (body is Player hit)
				hit.TakeDamage(Damage);

		QueueRedraw();
	}

	public override void _Draw()
	{
		float half = Mathf.DegToRad(FovDeg * 0.5f);
		float angle = _forward.Angle();
		var color = _saw ? new Color(1f, 0.3f, 0.3f, 0.18f) : new Color(1f, 0.9f, 0.3f, 0.10f);
		var points = new Vector2[18];
		for (int i = 0; i < 17; i++)
			points[i + 1] = Vector2.FromAngle(angle - half + 2f * half * i / 16f) * SightRange;
		DrawColoredPolygon(points, color);
	}
}
