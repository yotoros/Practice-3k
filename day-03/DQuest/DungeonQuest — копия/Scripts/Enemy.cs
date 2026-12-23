using Godot;
using System;

public partial class Enemy : CharacterBody2D
{
    public event Action<Enemy> Defeated;

    public Hero Target { get; set; }

    private int health = 2;
    private float attackCooldown = 0.0f;
    private float animationTimer = 0.0f;
    private int animationFrame = 0;
    private Sprite2D sprite;
    private float bounceTime = 0.0f;
    private float flashTimer = 0.0f;
    private Vector2 knockback = Vector2.Zero;

    public override void _Ready()
    {
        AddToGroup("enemies");

        CollisionLayer = 1;
        CollisionMask = 1;

        CollisionShape2D collision = new CollisionShape2D();
        collision.Shape = new CircleShape2D { Radius = 20 };
        AddChild(collision);

        Texture2D sheet = GD.Load<Texture2D>("res://Assets/sprites/slime_sheet.png");
        sprite = new Sprite2D();
        sprite.Texture = sheet;
        sprite.RegionEnabled = true;
        sprite.RegionRect = new Rect2(0, 0, 32, 32);
        sprite.ZIndex = 2;
        sprite.Scale = new Vector2(2, 2);
        // Случайная фаза, чтобы слизни прыгали не одновременно
        bounceTime = GD.Randf() * Mathf.Tau;
        AddChild(sprite);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Target == null || !GodotObject.IsInstanceValid(Target))
            return;

        float dt = (float)delta;
        if (attackCooldown > 0)
            attackCooldown -= dt;

        if (flashTimer > 0)
        {
            flashTimer -= dt;
            if (flashTimer <= 0)
                sprite.Modulate = Colors.White;
        }

        // Отбрасывание после удара
        if (knockback.Length() > 10.0f)
        {
            Velocity = knockback;
            MoveAndSlide();
            knockback = knockback.MoveToward(Vector2.Zero, 1400.0f * dt);
            return;
        }

        Vector2 toPlayer = Target.GlobalPosition - GlobalPosition;
        float distance = toPlayer.Length();

        if (distance > 46.0f)
        {
            Velocity = toPlayer.Normalized() * 78.0f;
            MoveAndSlide();
        }
        else
        {
            Velocity = Vector2.Zero;

            if (attackCooldown <= 0)
            {
                Target.TakeDamage(1);
                attackCooldown = 0.9f;
            }
        }

        // Слизень слегка сжимается и растягивается
        bounceTime += dt * 8.0f;
        float squash = Mathf.Sin(bounceTime) * 0.18f;
        sprite.Scale = new Vector2(2.0f + squash, 2.0f - squash);
        sprite.FlipH = toPlayer.X < 0;

        animationTimer += dt;
        if (animationTimer >= 0.16f)
        {
            animationTimer = 0;
            animationFrame = (animationFrame + 1) % 4;
            sprite.RegionRect = new Rect2(animationFrame * 32, 0, 32, 32);
        }
    }

    public void TakeDamage(int amount)
    {
        if (health <= 0)
            return;

        health -= amount;
        flashTimer = 0.12f;
        sprite.Modulate = new Color(4, 4, 4);
        knockback = (GlobalPosition - Target.GlobalPosition).Normalized() * 360.0f;
        Sfx.Play(this, health > 0 ? "hit" : "die");

        if (health <= 0)
        {
            RemoveFromGroup("enemies");
            SetPhysicsProcess(false);
            CollisionLayer = 0;
            CollisionMask = 0;
            Defeated?.Invoke(this);

            // Слизень расплывается и исчезает
            Tween tween = CreateTween();
            tween.TweenProperty(sprite, "scale", new Vector2(3.2f, 0.3f), 0.25);
            tween.Parallel().TweenProperty(sprite, "modulate:a", 0.0f, 0.25);
            tween.TweenCallback(Callable.From(QueueFree));
        }
    }
}
