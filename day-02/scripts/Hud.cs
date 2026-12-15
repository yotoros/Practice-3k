using Godot;

public partial class Hud : CanvasLayer
{
	[Signal] public delegate void StartPressedEventHandler();

	private Label _scoreLabel;
	private Label _messageLabel;
	private Button _startButton;
	private int _score;

	public override void _Ready()
	{
		_scoreLabel = GetNode<Label>("ScoreLabel");
		_messageLabel = GetNode<Label>("MessageLabel");
		_startButton = GetNode<Button>("StartButton");
		_startButton.Pressed += OnStartPressed;
	}

	public void AddScore(int amount)
	{
		_score += amount;
		_scoreLabel.Text = $"Счёт: {_score}";
	}

	public void SetState(GameState state)
	{
		switch (state)
		{
			case GameState.Menu:
				_messageLabel.Text = "Practice 3k";
				_messageLabel.Show();
				_startButton.Text = "Start";
				_startButton.Show();
				break;
			case GameState.Playing:
				_messageLabel.Hide();
				_startButton.Hide();
				_score = 0;
				_scoreLabel.Text = "Счёт: 0";
				break;
			case GameState.GameOver:
				_messageLabel.Text = $"Game Over\nСчёт: {_score}";
				_messageLabel.Show();
				_startButton.Text = "Retry";
				_startButton.Show();
				break;
		}
	}

	private void OnStartPressed()
	{
		EmitSignal(SignalName.StartPressed);
	}
}
