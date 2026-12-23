using Godot;
using System;

public partial class Game : Node2D
{
	private static bool skipMenu = false; // после «Сыграть снова» меню не показываем

	// Ссылка хранится в поле: иначе сборщик мусора выгружает текстуру и пол белеет
	private Texture2D tiles;
	private Hero hero;
	private Camera2D camera;
	private Label counter;
	private Label message;
	private readonly Sprite2D[] hearts = new Sprite2D[5];
	private Control overlay;
	private int enemiesLeft = 4;
	private int lastHealth = 5;
	private float shake = 0.0f;
	private bool finished = false;
	private bool inMenu = false;
	private bool paused = false;

	public override void _Ready()
	{
		// Пиксельная графика без размытия (действует и на спрайты)
		TextureFilter = TextureFilterEnum.Nearest;
		RenderingServer.SetDefaultClearColor(new Color("#171722"));

		tiles = GD.Load<Texture2D>("res://Assets/tiles/dungeon_tileset.png");

		CreateArena();
		CreateProps();
		CreateUI();

		camera = new Camera2D { Position = new Vector2(480, 300) };
		AddChild(camera);

		hero = new Hero();
		AddChild(hero);
		hero.Position = new Vector2(480, 300);
		hero.HealthChanged += OnHealthChanged;
		hero.Died += OnPlayerDied;

		Vector2[] enemyPositions =
		{
			new Vector2(250, 190),
			new Vector2(700, 190),
			new Vector2(260, 420),
			new Vector2(700, 420)
		};

		foreach (Vector2 spawn in enemyPositions)
		{
			Enemy enemy = new Enemy();
			enemy.Target = hero;
			enemy.Defeated += OnEnemyDefeated;
			AddChild(enemy);
			enemy.Position = spawn;
		}

		UpdateHud();
		message.Text = "Убей слизней! Бей бочки, бери кристаллы и сундуки";

		if (!skipMenu)
		{
			inMenu = true;
			SetActive(false);
			ShowOverlay("DUNGEON QUEST", "Очисти подземелье от слизней",
				("Играть", StartGame), ("Выход", Quit));
		}
	}

	private void SetActive(bool active)
	{
		hero.SetPhysicsProcess(active);
		foreach (Node node in GetTree().GetNodesInGroup("enemies"))
			node.SetPhysicsProcess(active);
	}

	private void StartGame()
	{
		inMenu = false;
		paused = false;
		CloseOverlay();
		SetActive(true);
	}

	private void Restart()
	{
		skipMenu = true;
		GetTree().ReloadCurrentScene();
	}

	private void ToMenu()
	{
		skipMenu = false;
		GetTree().ReloadCurrentScene();
	}

	private void Quit() => GetTree().Quit();

	public override void _Draw()
	{
		DrawRect(new Rect2(0, 0, 960, 600), new Color("#171722"));
		DrawRect(new Rect2(64, 64, 832, 472), new Color("#45414e"));

		DrawFloor();

		DrawWalls();
		DrawTorchLight(new Vector2(145, 115));
		DrawTorchLight(new Vector2(815, 115));
		DrawTorchLight(new Vector2(145, 485));
		DrawTorchLight(new Vector2(815, 485));
	}

	private void DrawWalls()
	{
		// Ряд 1 тайлсета — каменная кладка
		for (int x = 32; x < 928; x += 32)
		{
			Rect2 source = new Rect2((x / 32 % 8) * 16, 16, 16, 16);
			DrawTextureRectRegion(tiles, new Rect2(x, 32, 32, 32), source);
			DrawTextureRectRegion(tiles, new Rect2(x, 536, 32, 32), source);
		}

		for (int y = 64; y < 536; y += 32)
		{
			int height = Math.Min(32, 536 - y);
			Rect2 source = new Rect2((y / 32 % 8) * 16, 16, 16, height / 2);
			DrawTextureRectRegion(tiles, new Rect2(32, y, 32, height), source);
			DrawTextureRectRegion(tiles, new Rect2(896, y, 32, height), source);
		}

		// Светлый верхний край и тень под верхней стеной
		DrawRect(new Rect2(32, 32, 896, 4), new Color("#777080"));
		DrawRect(new Rect2(64, 64, 832, 10), new Color(0, 0, 0, 0.35f));
	}

	private void DrawTorchLight(Vector2 center)
	{
		// Несколько прозрачных кругов дают мягкое свечение
		for (int radius = 70; radius >= 20; radius -= 10)
			DrawCircle(center, radius, new Color(1.0f, 0.6f, 0.2f, 0.025f));
	}

	private void DrawFloor()
	{
		// Одинаковое зерно: пол не меняется после перезапуска
		Random random = new Random(7);

		for (int y = 64; y < 536; y += 32)
			for (int x = 64; x < 896; x += 32)
			{
				int column = random.Next(8);
				// Ряд 0 — обычный пол, ряд 2 — пол с трещинами
				int row = random.Next(100) < 3 ? 2 : 0;
				// Плитка с трещиной темнее обычной, поэтому подсвечиваем её
				Color tint = row == 2 ? new Color(1.18f, 1.18f, 1.18f) : Colors.White;
				// Нижний ряд обрезается по границе арены
				int height = Math.Min(32, 536 - y);

				DrawTextureRectRegion(
					tiles,
					new Rect2(x, y, 32, height),
					new Rect2(column * 16, row * 16, 16, height / 2),
					tint);
			}
	}

	private void CreateArena()
	{
		AddWall(new Vector2(480, 48), new Vector2(896, 32));
		AddWall(new Vector2(480, 552), new Vector2(896, 32));
		AddWall(new Vector2(48, 300), new Vector2(32, 536));
		AddWall(new Vector2(912, 300), new Vector2(32, 536));
	}

	private void AddWall(Vector2 position, Vector2 size)
	{
		StaticBody2D wall = new StaticBody2D();
		wall.Position = position;
		wall.CollisionLayer = 1;
		wall.CollisionMask = 1;

		CollisionShape2D collision = new CollisionShape2D();
		collision.Shape = new RectangleShape2D { Size = size };
		wall.AddChild(collision);
		AddChild(wall);
	}

	private void CreateProps()
	{
		Texture2D propsTexture = GD.Load<Texture2D>("res://Assets/sprites/dungeon_props.png");
		Vector2[] torches = { new(145, 115), new(815, 115), new(145, 485), new(815, 485) };
		foreach (Vector2 torch in torches)
			AddProp(propsTexture, 0, torch);

		AddItem(ItemKind.Chest, new Vector2(92, 508));
		AddItem(ItemKind.Chest, new Vector2(868, 90));

		AddItem(ItemKind.Crystal, new Vector2(480, 115));
		AddItem(ItemKind.Crystal, new Vector2(88, 310));
		AddItem(ItemKind.Crystal, new Vector2(872, 290));

		// В двух случайных бочках спрятано сердце
		Vector2[] barrels = { new(88, 90), new(116, 88), new(90, 118), new(870, 510), new(838, 510) };
		int first = (int)(GD.Randi() % 5);
		int second = (first + 1 + (int)(GD.Randi() % 4)) % 5;
		for (int i = 0; i < barrels.Length; i++)
			AddItem(ItemKind.Barrel, barrels[i], i == first || i == second);
	}

	private void AddItem(ItemKind kind, Vector2 position, bool hasHeart = false)
	{
		AddChild(new Item { Kind = kind, Position = position, HasHeart = hasHeart });
	}

	private void AddProp(Texture2D texture, int index, Vector2 position)
	{
		Sprite2D prop = new Sprite2D();
		prop.Texture = texture;
		prop.RegionEnabled = true;
		prop.RegionRect = new Rect2(index * 32, 0, 32, 32);
		prop.Position = position;
		prop.ZIndex = 1;
		AddChild(prop);
	}

	private void CreateUI()
	{
		CanvasLayer layer = new CanvasLayer();
		AddChild(layer);

		Texture2D icons = GD.Load<Texture2D>("res://Assets/ui/ui_icons.png");
		for (int i = 0; i < hearts.Length; i++)
		{
			hearts[i] = new Sprite2D
			{
				Texture = icons,
				RegionEnabled = true,
				RegionRect = new Rect2(0, 0, 32, 32),
				Position = new Vector2(48 + i * 30, 17),
				TextureFilter = TextureFilterEnum.Nearest
			};
			layer.AddChild(hearts[i]);
		}

		counter = MakeLabel(20, new Color("#ffffff"));
		counter.Position = new Vector2(628, 3);
		counter.Size = new Vector2(300, 28);
		counter.HorizontalAlignment = HorizontalAlignment.Right;
		layer.AddChild(counter);

		message = MakeLabel(18, new Color("#f6d78b"));
		message.Position = new Vector2(180, 539);
		message.Size = new Vector2(600, 28);
		message.HorizontalAlignment = HorizontalAlignment.Center;
		layer.AddChild(message);

		Label controls = MakeLabel(14, new Color("#c9c4d2"));
		controls.Text = "WASD — движение     ЛКМ / SPACE — удар     ESC — пауза     R — перезапуск";
		controls.Position = new Vector2(20, 575);
		controls.Size = new Vector2(920, 22);
		controls.HorizontalAlignment = HorizontalAlignment.Center;
		layer.AddChild(controls);
	}

	private static Label MakeLabel(int size, Color color)
	{
		Label label = new Label();
		label.AddThemeFontSizeOverride("font_size", size);
		label.AddThemeColorOverride("font_color", color);
		label.AddThemeColorOverride("font_outline_color", Colors.Black);
		label.AddThemeConstantOverride("outline_size", 6);
		return label;
	}

	// Затемнённое окно с заголовком и кнопками: меню, пауза, победа, поражение
	private void ShowOverlay(string title, string subtitle, params (string Text, Action Run)[] buttons)
	{
		CloseOverlay();
		CanvasLayer layer = new CanvasLayer { Layer = 2 };
		AddChild(layer);

		overlay = new ColorRect { Color = new Color(0.05f, 0.04f, 0.08f, 0.82f), Size = new Vector2(960, 600) };
		layer.AddChild(overlay);

		VBoxContainer box = new VBoxContainer { Position = new Vector2(280, 150), Size = new Vector2(400, 300) };
		box.AddThemeConstantOverride("separation", 14);
		overlay.AddChild(box);

		Label head = MakeLabel(44, new Color("#f6d78b"));
		head.Text = title;
		head.HorizontalAlignment = HorizontalAlignment.Center;
		box.AddChild(head);

		Label sub = MakeLabel(18, new Color("#c9c4d2"));
		sub.Text = subtitle;
		sub.HorizontalAlignment = HorizontalAlignment.Center;
		box.AddChild(sub);

		bool first = true;
		foreach (var (text, run) in buttons)
		{
			Button button = new Button { Text = text, CustomMinimumSize = new Vector2(240, 46) };
			button.SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter;
			button.AddThemeFontSizeOverride("font_size", 22);
			button.Pressed += () =>
			{
				Sfx.Play(this, "click");
				run();
			};
			box.AddChild(button);
			if (first) button.GrabFocus();
			first = false;
		}
	}

	private void CloseOverlay()
	{
		overlay?.GetParent().QueueFree();
		overlay = null;
	}

	private void UpdateHud()
	{
		if (hero == null) return;

		for (int i = 0; i < hearts.Length; i++)
			hearts[i].RegionRect = new Rect2(i < hero.Health ? 0 : 32, 0, 32, 32);

		counter.Text = $"Слизней: {enemiesLeft}";
	}

	private void OnHealthChanged(int health)
	{
		if (health < lastHealth) shake = 0.25f;
		lastHealth = health;
		UpdateHud();
	}

	private void OnEnemyDefeated(Enemy enemy)
	{
		enemiesLeft--;
		UpdateHud();

		if (enemiesLeft <= 0 && !finished)
			Finish(true);
	}

	private void OnPlayerDied()
	{
		if (!finished)
			Finish(false);
	}

	private async void Finish(bool won)
	{
		finished = true;
		message.Text = "";
		SetActive(false);

		// Пауза, чтобы увидеть последний удар
		await ToSignal(GetTree().CreateTimer(0.6), SceneTreeTimer.SignalName.Timeout);
		if (!IsInsideTree()) return;

		Sfx.Play(this, won ? "win" : "lose");
		ShowOverlay(won ? "ПОБЕДА!" : "ТЫ ПОГИБ",
			won ? $"Подземелье очищено. Осталось здоровья: {hero.Health}/5" : "Слизни оказались сильнее",
			("Сыграть снова", Restart), ("В меню", ToMenu), ("Выход", Quit));
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event is not InputEventKey { Pressed: true, Echo: false } key) return;

		if (key.PhysicalKeycode == Key.R && !inMenu)
			Restart();
		else if (key.PhysicalKeycode == Key.Escape && !inMenu && !finished)
		{
			if (paused)
				StartGame();
			else
			{
				paused = true;
				SetActive(false);
				ShowOverlay("ПАУЗА", "ESC — продолжить",
					("Продолжить", StartGame), ("Заново", Restart), ("В меню", ToMenu));
			}
		}
	}

	public override void _Process(double delta)
	{
		shake = Mathf.Max(0, shake - (float)delta);
		camera.Offset = new Vector2((float)GD.RandRange(-1.0, 1.0), (float)GD.RandRange(-1.0, 1.0)) * shake * 28.0f;
	}
}
