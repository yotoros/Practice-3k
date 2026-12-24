using Godot;
using System.Collections.Generic;

public partial class BulletPool : Node2D
{
	[Export] private PackedScene _bulletScene;
	[Export] private int _size = 24;

	private readonly Queue<Bullet> _free = new();

	public int Size => _size;
	public int Active => _size - _free.Count;

	public override void _Ready()
	{
		for (int i = 0; i < _size; i++)
		{
			var bullet = _bulletScene.Instantiate<Bullet>();
			AddChild(bullet);
			Sleep(bullet);
			_free.Enqueue(bullet);
		}
		if (!Performance.HasCustomMonitor("game/active_bullets"))
			Performance.AddCustomMonitor("game/active_bullets", Callable.From(() => Active));
	}

	public override void _ExitTree()
	{
		if (Performance.HasCustomMonitor("game/active_bullets"))
			Performance.RemoveCustomMonitor("game/active_bullets");
	}

	// Если свободных пуль нет, выстрел пропускается
	public Bullet Get(Vector2 pos, Vector2 dir)
	{
		if (_free.Count == 0)
			return null;
		var bullet = _free.Dequeue();
		bullet.Reset(pos, dir);
		bullet.ProcessMode = ProcessModeEnum.Inherit;
		bullet.Show();
		return bullet;
	}

	public void Return(Bullet bullet)
	{
		if (!bullet.Visible)
			return;
		Sleep(bullet);
		_free.Enqueue(bullet);
	}

	private static void Sleep(Bullet bullet)
	{
		bullet.Hide();
		bullet.Velocity = Vector2.Zero;
		bullet.Position = new Vector2(-100, -100);
		bullet.ProcessMode = ProcessModeEnum.Disabled;
	}
}
