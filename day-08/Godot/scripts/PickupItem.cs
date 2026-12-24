using Godot;

public enum ItemType
{
	Coin,
	Heart
}

public partial class PickupItem : Area2D
{
	[Signal] public delegate void CollectedEventHandler(PickupItem item);

	[Export] public ItemType Type = ItemType.Coin;
	[Export] public int Value = 10;

	private bool _taken;

	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;

		var sprite = GetNode<Sprite2D>("Sprite2D");
		var tween = sprite.CreateTween().SetLoops();
		tween.TweenProperty(sprite, "position:y", -6f, 0.6).SetTrans(Tween.TransitionType.Sine);
		tween.TweenProperty(sprite, "position:y", 0f, 0.6).SetTrans(Tween.TransitionType.Sine);
	}

	private void OnBodyEntered(Node2D body)
	{
		if (_taken || !body.IsInGroup("player"))
			return;

		_taken = true;
		EmitSignal(SignalName.Collected, this);
		Fx.Burst(GetParent(), Position, Type == ItemType.Coin ? Colors.Gold : Colors.HotPink);

		var tween = CreateTween();
		tween.TweenProperty(this, "modulate:a", 0f, 0.25);
		tween.Parallel().TweenProperty(this, "scale", new Vector2(1.6f, 1.6f), 0.25);
		tween.TweenCallback(Callable.From(Respawn));
	}

	private void Respawn()
	{
		Position = new Vector2((float)GD.RandRange(60.0, 420.0), (float)GD.RandRange(260.0, 560.0));
		Scale = Vector2.One;
		CreateTween().TweenProperty(this, "modulate:a", 1f, 0.4).SetDelay(1.5)
			.Finished += () => _taken = false;
	}
}
