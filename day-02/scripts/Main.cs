using Godot;

public partial class Main : Node
{
	private Player _player;
	private Hud _hud;
	private Timer _scoreTimer;
	private BulletPool _bulletPool;
	private GameState _state = GameState.Menu;

	public override void _Ready()
	{
		_player = GetNode<Player>("Player");
		_hud = GetNode<Hud>("Hud");
		_scoreTimer = GetNode<Timer>("ScoreTimer");
		_bulletPool = GetNode<BulletPool>("BulletPool");

		_player.Hit += OnPlayerHit;
		_hud.StartPressed += NewGame;
		_scoreTimer.Timeout += OnScoreTimerTimeout;
		GetNode<Coin>("Coin").Collected += OnCoinCollected;

		SetState(GameState.Menu);
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (_state == GameState.Playing && @event.IsActionPressed("ui_accept"))
			_bulletPool.Get(_player.Position, Vector2.Up);
	}

	private void NewGame()
	{
		_player.Start(new Vector2(240, 450));
		SetState(GameState.Playing);
	}

	private void OnPlayerHit()
	{
		SetState(GameState.GameOver);
	}

	private void OnScoreTimerTimeout()
	{
		_hud.AddScore(1);
	}

	private void OnCoinCollected()
	{
		_hud.AddScore(10);
	}

	private void SetState(GameState s)
	{
		_state = s;
		_hud.SetState(s);
		switch (s)
		{
			case GameState.Playing: _scoreTimer.Start(); break;
			case GameState.GameOver: _scoreTimer.Stop(); break;
		}
	}
}
