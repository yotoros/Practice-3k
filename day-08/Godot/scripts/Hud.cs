using Godot;

public partial class Hud : CanvasLayer
{
	[Signal] public delegate void StartPressedEventHandler();

	private Label _scoreLabel;
	private Label _messageLabel;
	private Label _hintLabel;
	private Button _startButton;
	private ColorRect _shade;
	private ProgressBar _healthBar;
	private int _score;

	public override void _Ready()
	{
		_shade = GetNode<ColorRect>("Root/Shade");
		_scoreLabel = GetNode<Label>("Root/TopBar/ScoreLabel");
		_healthBar = GetNode<ProgressBar>("Root/TopBar/HealthBar");
		_messageLabel = GetNode<Label>("Root/MessageLabel");
		_hintLabel = GetNode<Label>("Root/HintLabel");
		_startButton = GetNode<Button>("Root/StartButton");
		_startButton.Pressed += () => EmitSignal(SignalName.StartPressed);
	}

	public void AddScore(int amount)
	{
		_score += amount;
		_scoreLabel.Text = $"Счёт: {_score}";
	}

	public void SetHealth(int value) => _healthBar.Value = value;

	public void SetState(GameState state)
	{
		bool playing = state == GameState.Playing;
		_shade.Visible = !playing;
		_messageLabel.Visible = !playing;
		_hintLabel.Visible = !playing;
		_startButton.Visible = !playing;

		switch (state)
		{
			case GameState.Menu:
				_messageLabel.Text = "Practice 3k";
				_startButton.Text = "Start";
				break;
			case GameState.Playing:
				_score = 0;
				_scoreLabel.Text = "Счёт: 0";
				break;
			case GameState.GameOver:
				_messageLabel.Text = $"Game Over\nСчёт: {_score}";
				_startButton.Text = "Retry";
				break;
		}

		if (!playing)
			_startButton.GrabFocus();
	}
}
