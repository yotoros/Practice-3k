using Godot;
using System;

public partial class Hero : CharacterBody2D
{
    public event Action<int> HealthChanged;
    public event Action Died;

    public int Health { get; private set; } = 5;

    private float powerTimer = 0.0f;

    private const float MoveSpeed = 210.0f;
    private Vector2 facing = Vector2.Down;
    private Sprite2D sprite;
    private Sprite2D slash;
    private float attackCooldown = 0.0f;
    private float slashTimer = 0.0f;
    private float animationTimer = 0.0f;
    private int animationFrame = 0;
    private int directionRow = 0;
    private float invulnerabilityTimer = 0.0f;

    public override void _Ready()
    {
        AddToGroup("hero");
        CollisionLayer = 1;
        CollisionMask = 1;

        CollisionShape2D collision = new CollisionShape2D();
        collision.Shape = new CircleShape2D { Radius = 18 };
        AddChild(collision);

        Texture2D sheet = GD.Load<Texture2D>("res://Assets/sprites/hero_sheet.png");

        sprite = new Sprite2D();
        sprite.Texture = sheet;
        sprite.RegionEnabled = true;
        sprite.RegionRect = new Rect2(0, 0, 32, 32);
        sprite.ZIndex = 2;
        sprite.Scale = new Vector2(2, 2);
        AddChild(sprite);

        Texture2D slashSheet = GD.Load<Texture2D>("res://Assets/effects/sword_slash.png");
        slash = new Sprite2D();
        slash.Texture = slashSheet;
        slash.RegionEnabled = true;
        slash.RegionRect = new Rect2(0, 0, 32, 32);
        slash.Visible = false;
        slash.ZIndex = 3;
        slash.Scale = new Vector2(2, 2);
        AddChild(slash);

        AddKeyAction("move_left", Key.A);
        AddKeyAction("move_right", Key.D);
        AddKeyAction("move_up", Key.W);
        AddKeyAction("move_down", Key.S);

        if (!InputMap.HasAction("attack"))
            InputMap.AddAction("attack");

        InputMap.ActionAddEvent("attack", new InputEventKey { PhysicalKeycode = Key.Space });
        InputMap.ActionAddEvent("attack", new InputEventMouseButton { ButtonIndex = MouseButton.Left });
    }

    private void AddKeyAction(string action, Key key)
    {
        if (!InputMap.HasAction(action))
            InputMap.AddAction(action);

        InputMap.ActionAddEvent(action, new InputEventKey { PhysicalKeycode = key });
    }

    public override void _Process(double delta)
    {
        // Мигание, пока герой неуязвим
        bool blink = Health > 0 && invulnerabilityTimer > 0 && (int)(invulnerabilityTimer * 14) % 2 == 0;
        sprite.Modulate = blink ? new Color(1, 0.35f, 0.35f, 0.6f)
            : powerTimer > 0 ? new Color(0.6f, 1.4f, 1.6f) : Colors.White;
        slash.Modulate = powerTimer > 0 ? new Color(0.4f, 1.0f, 1.0f) : Colors.White;

        // Эффект удара гаснет даже после победы, когда физика героя выключена
        if (slashTimer > 0)
        {
            slashTimer -= (float)delta;
            if (slashTimer <= 0)
                slash.Visible = false;

            // 4 кадра взмаха по 0.04 секунды
            int slashFrame = Mathf.Clamp((int)((0.16f - slashTimer) / 0.04f), 0, 3);
            slash.RegionRect = new Rect2(slashFrame * 32, 0, 32, 32);
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        if (powerTimer > 0) powerTimer -= dt;

        if (attackCooldown > 0) attackCooldown -= dt;
        if (invulnerabilityTimer > 0) invulnerabilityTimer -= dt;

        Vector2 input = Input.GetVector("move_left", "move_right", "move_up", "move_down");
        Velocity = input * MoveSpeed;
        MoveAndSlide();

        if (input.Length() > 0.1f)
        {
            facing = input.Normalized();
            UpdateDirectionRow();
            animationTimer += dt;

            if (animationTimer >= 0.12f)
            {
                animationTimer = 0;
                animationFrame = (animationFrame + 1) % 4;
            }
        }
        else
        {
            animationFrame = 0;
        }

        sprite.RegionRect = new Rect2(animationFrame * 32, directionRow * 32, 32, 32);

        if (Input.IsActionJustPressed("attack"))
            Attack();
    }

    private void UpdateDirectionRow()
    {
        if (Mathf.Abs(facing.X) > Mathf.Abs(facing.Y))
            directionRow = facing.X < 0 ? 1 : 2;
        else
            directionRow = facing.Y < 0 ? 3 : 0;
    }

    private void Attack()
    {
        if (attackCooldown > 0)
            return;

        attackCooldown = 0.32f;
        Sfx.Play(this, "swing");

        foreach (Node node in GetTree().GetNodesInGroup("breakables"))
        {
            if (node is Item item)
            {
                Vector2 toItem = item.GlobalPosition - GlobalPosition;
                if (toItem.Length() <= 85.0f && facing.Dot(toItem.Normalized()) > 0.1f)
                    item.Break();
            }
        }
        slashTimer = 0.16f;
        slash.Visible = true;
        slash.Position = facing * 46.0f;
        // Дуга на картинке смотрит вверх, поэтому добавляем четверть оборота
        slash.Rotation = facing.Angle() + Mathf.Pi / 2;
        slash.RegionRect = new Rect2(0, 0, 32, 32);

        foreach (Node node in GetTree().GetNodesInGroup("enemies"))
        {
            if (node is Enemy enemy)
            {
                Vector2 toEnemy = enemy.GlobalPosition - GlobalPosition;
                if (toEnemy.Length() <= 85.0f && facing.Dot(toEnemy.Normalized()) > 0.1f)
                    enemy.TakeDamage(powerTimer > 0 ? 2 : 1);
            }
        }
    }

    public void Heal(int amount)
    {
        Health = Math.Min(5, Health + amount);
        HealthChanged?.Invoke(Health);
    }

    public void Empower(float seconds) => powerTimer = seconds;

    public void TakeDamage(int amount)
    {
        if (invulnerabilityTimer > 0 || Health <= 0)
            return;

        Health -= amount;
        Sfx.Play(this, "hurt");
        invulnerabilityTimer = 0.65f;
        HealthChanged?.Invoke(Health);

        if (Health <= 0)
            Died?.Invoke();
    }
}
