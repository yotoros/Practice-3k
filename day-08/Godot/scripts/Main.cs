using Godot;

public partial class Main : Node
{
	private Player _player;
	private Hud _hud;
	private Timer _scoreTimer;
	private BulletPool _bulletPool;
	private Enemy _enemy;
	private Node _hazards;
	private GameState _state = GameState.Menu;

	public override void _Ready()
	{
		_player = GetNode<Player>("Player");
		_hud = GetNode<Hud>("Hud");
		_scoreTimer = GetNode<Timer>("ScoreTimer");
		_bulletPool = GetNode<BulletPool>("BulletPool");
		_enemy = GetNode<Enemy>("Enemy");
		_hazards = GetNode("Hazards");

		_player.Hit += OnPlayerHit;
		_player.HealthChanged += _hud.SetHealth;
		_hud.StartPressed += NewGame;
		_scoreTimer.Timeout += () => _hud.AddScore(1);
		GetNode<PickupItem>("Coin").Collected += OnItemCollected;
		GetNode<PickupItem>("Heart").Collected += OnItemCollected;
		foreach (var node in _bulletPool.GetChildren())
			((Bullet)node).HitEnemy += () => _hud.AddScore(5);

		SetState(GameState.Menu);
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (_state == GameState.Playing && @event.IsActionPressed("ui_accept"))
			_bulletPool.Get(_player.Position, Vector2.Up);
	}

	private void NewGame()
	{
		SetState(GameState.Playing);
		_player.Start(new Vector2(240, 450));
		_enemy.Respawn();
	}

	private void OnPlayerHit() => SetState(GameState.GameOver);

	private void OnItemCollected(PickupItem item)
	{
		if (item.Type == ItemType.Coin)
			_hud.AddScore(10);
		else
			_player.Heal(20);
	}

	private void SetState(GameState s)
	{
		_state = s;
		_hud.SetState(s);
		bool playing = s == GameState.Playing;
		_hazards.ProcessMode = playing ? Node.ProcessModeEnum.Inherit : Node.ProcessModeEnum.Disabled;
		_enemy.SetDeferred(RigidBody2D.PropertyName.Freeze, !playing);
		if (playing) _scoreTimer.Start();
		else _scoreTimer.Stop();
	}
}
