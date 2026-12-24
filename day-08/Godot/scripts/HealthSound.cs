using Godot;

// Подписчик: звук урона. Игрок о нём ничего не знает
public partial class HealthSound : Node
{
	private Player _player;
	private int _last;

	public override void _Ready()
	{
		_player = GetNode<Player>("../Player");
		_last = _player.MaxHealth;
		_player.HealthChanged += OnHealthChanged;
	}

	public override void _ExitTree()
	{
		if (IsInstanceValid(_player))
			_player.HealthChanged -= OnHealthChanged;
	}

	private void OnHealthChanged(int health)
	{
		if (health < _last)
			Sfx.Play(this, "hurt");
		_last = health;
	}
}
