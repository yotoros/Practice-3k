using Godot;
using System.Collections.Generic;

// Клавиша 1: замер без пула, клавиша 2: с пулом. Сценарий в обоих случаях одинаковый:
// 20 слизней, 50 монет, 5 секунд стрельбы по 100 выстрелов в секунду
public partial class Benchmark : Node
{
	private const double Duration = 5.0;
	private readonly List<Node> _spawned = new();
	private BulletPool _pool;
	private PackedScene _bullet;
	private bool _running, _usePool;
	private double _time, _sum, _max, _toShoot;
	private int _frames, _maxNodes;
	private ulong _last;

	public override void _Ready()
	{
		_pool = GetNode<BulletPool>("../BulletPool");
		_bullet = GD.Load<PackedScene>("res://scenes/bullet.tscn");
	}

	public override void _UnhandledKeyInput(InputEvent @event)
	{
		if (_running || @event is not InputEventKey { Pressed: true, Echo: false } key)
			return;
		if (key.PhysicalKeycode == Key.Key1) Start(false);
		else if (key.PhysicalKeycode == Key.Key2) Start(true);
	}

	public void Start(bool usePool)
	{
		// Замер запускается только из меню, чтобы игра не мешала
		if (!GetNode<Button>("../Hud/Root/StartButton").Visible)
			return;
		_usePool = usePool;
		_running = true;
		_time = _sum = _max = _toShoot = 0;
		_frames = _maxNodes = 0;
		DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Disabled);
		Spawn("res://scenes/enemy.tscn", 20);
		Spawn("res://scenes/coin.tscn", 50);
		_pool.ProcessMode = ProcessModeEnum.Inherit;
		_last = Time.GetTicksUsec();
		GD.Print(usePool ? "Замер С пулом..." : "Замер БЕЗ пула...");
	}

	private void Spawn(string path, int count)
	{
		var scene = GD.Load<PackedScene>(path);
		for (int i = 0; i < count; i++)
		{
			var node = scene.Instantiate<Node2D>();
			node.Position = new Vector2(50 + i * 37 % 380, 80 + i * 53 % 500);
			AddChild(node);
			_spawned.Add(node);
		}
	}

	public override void _Process(double delta)
	{
		if (!_running)
			return;

		ulong now = Time.GetTicksUsec();
		double ms = (now - _last) / 1000.0;
		_last = now;
		_time += ms / 1000.0;
		if (_frames++ > 0)
		{
			_sum += ms;
			_max = Mathf.Max(_max, ms);
		}
		_maxNodes = Mathf.Max(_maxNodes, (int)Performance.GetMonitor(Performance.Monitor.ObjectNodeCount));

		for (_toShoot += ms / 10.0; _toShoot >= 1; _toShoot--)
		{
			var pos = new Vector2((float)GD.RandRange(60.0, 420.0), 650);
			if (_usePool)
				_pool.Get(pos, Vector2.Up);
			else
			{
				var bullet = _bullet.Instantiate<Bullet>();
				AddChild(bullet);
				bullet.Reset(pos, Vector2.Up);
			}
		}

		if (_time >= Duration)
			Finish();
	}

	private void Finish()
	{
		_running = false;
		double memory = Performance.GetMonitor(Performance.Monitor.MemoryStatic) / 1048576.0;
		string result = $"{(_usePool ? "С пулом" : "Без пула")}: средний кадр {_sum / (_frames - 1):0.00} мс, " +
			$"максимальный {_max:0.00} мс, узлов до {_maxNodes}, память {memory:0.0} МБ";
		GD.Print(result);
		GetNode<Label>("../Hud/Root/HintLabel").Text = result.Replace(", ", "\n");

		foreach (var node in _spawned) node.QueueFree();
		_spawned.Clear();
		foreach (var child in GetChildren())
			if (child is Bullet) child.QueueFree();
		foreach (var child in _pool.GetChildren())
			_pool.Return((Bullet)child);
		_pool.ProcessMode = ProcessModeEnum.Disabled;
		DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Enabled);
	}
}
