using Godot;

public partial class Main : Node
{
	[Export] public int WinScore = 100;

	private static bool _autoStart;

	private Player _player;
	private Hud _hud;
	private Timer _scoreTimer;
	private BulletPool _bulletPool;
	private Enemy _enemy;
	private Node _hazards;
	private Camera2D _camera;
	private GameState _state = GameState.Menu;
	private float _cooldown;
	private float _shake;
	private int _lastHealth;

	public override void _Ready()
	{
		_player = GetNode<Player>("Player");
		_hud = GetNode<Hud>("Hud");
		_scoreTimer = GetNode<Timer>("ScoreTimer");
		_bulletPool = GetNode<BulletPool>("BulletPool");
		_enemy = GetNode<Enemy>("Enemy");
		_hazards = GetNode("Hazards");
		_camera = _player.GetNode<Camera2D>("Camera2D");
		_lastHealth = _player.MaxHealth;

		_player.Hit += OnPlayerHit;
		_player.HealthChanged += OnHealthChanged;
		_hud.StartPressed += OnStartPressed;
		_scoreTimer.Timeout += () => AddScore(1);
		GetNode<PickupItem>("Coin").Collected += OnItemCollected;
		GetNode<PickupItem>("Heart").Collected += OnItemCollected;
		foreach (var node in _bulletPool.GetChildren())
			((Bullet)node).HitEnemy += () => AddScore(5);

		SetState(GameState.Menu);
		if (_autoStart)
		{
			_autoStart = false;
			CallDeferred(MethodName.NewGame);
		}
	}

	public override void _ExitTree()
	{
		// Отписываемся, чтобы после рестарта подписки не дублировались
		_player.Hit -= OnPlayerHit;
		_player.HealthChanged -= OnHealthChanged;
		_hud.StartPressed -= OnStartPressed;
		Engine.TimeScale = 1.0;
	}

	public override void _PhysicsProcess(double delta)
	{
		_cooldown -= (float)delta;
		if (_state == GameState.Playing && _cooldown <= 0f && Input.IsActionPressed("ui_accept"))
		{
			_cooldown = _player.ShotCooldown;
			_bulletPool.Get(_player.Position, Vector2.Up);
			Sfx.Play(this, "shoot");
		}
	}

	public override void _Process(double delta)
	{
		// Тряска камеры с затуханием
		_shake = Mathf.Max(0f, _shake - (float)delta);
		_camera.Offset = new Vector2((float)GD.RandRange(-1.0, 1.0), (float)GD.RandRange(-1.0, 1.0)) * _shake * 30f;
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (!@event.IsActionPressed("ui_cancel"))
			return;
		if (_state == GameState.Playing) SetState(GameState.Paused);
		else if (_state == GameState.Paused) SetState(GameState.Playing);
	}

	private void OnStartPressed()
	{
		if (_state == GameState.Menu) NewGame();
		else if (_state == GameState.Paused) SetState(GameState.Playing);
		else
		{
			// Перезагрузка сцены сбрасывает счёт, таймеры и объекты
			_autoStart = true;
			GetTree().ReloadCurrentScene();
		}
	}

	private void NewGame()
	{
		SetState(GameState.Playing);
		_player.Start(new Vector2(240, 450));
		_enemy.Respawn();
	}

	private void AddScore(int amount)
	{
		if (_state != GameState.Playing)
			return;
		_hud.AddScore(amount);
		if (_hud.Score >= WinScore)
		{
			Sfx.Play(this, "win");
			SetState(GameState.Won);
		}
	}

	private void OnHealthChanged(int health)
	{
		if (health < _lastHealth)
		{
			_shake = 0.3f;
			HitStop();
		}
		_lastHealth = health;
		_hud.SetHealth(health * 100 / _player.MaxHealth);
	}

	private async void HitStop()
	{
		Engine.TimeScale = 0.15;
		await ToSignal(GetTree().CreateTimer(0.05, true, false, true), SceneTreeTimer.SignalName.Timeout);
		Engine.TimeScale = 1.0;
	}

	private void OnPlayerHit()
	{
		Sfx.Play(this, "lose");
		SetState(GameState.Lost);
	}

	private void OnItemCollected(PickupItem item)
	{
		Sfx.Play(this, "coin");
		if (item.Type == ItemType.Coin) AddScore(item.Value);
		else _player.Heal(item.Value);
	}

	// Единственное место, где меняется состояние игры
	private void SetState(GameState s)
	{
		_state = s;
		_hud.SetState(s);
		bool playing = s == GameState.Playing;
		var mode = playing ? ProcessModeEnum.Inherit : ProcessModeEnum.Disabled;
		_hazards.ProcessMode = mode;
		_player.ProcessMode = mode;
		_bulletPool.ProcessMode = mode;
		_enemy.SetDeferred(RigidBody2D.PropertyName.Freeze, !playing);
		if (playing && _scoreTimer.IsStopped()) _scoreTimer.Start();
		_scoreTimer.Paused = !playing;
	}
}
