using Godot;

public enum ItemKind { Chest, Crystal, Barrel, Heart }

// Сундук лечит, кристалл усиливает меч, бочка разбивается, сердце подбирается
public partial class Item : Sprite2D
{
    public ItemKind Kind { get; set; }
    public bool HasHeart { get; set; }

    private bool used = false;
    private bool warned = false;

    public override void _Ready()
    {
        RegionEnabled = true;
        ZIndex = 1;

        if (Kind == ItemKind.Heart)
        {
            Texture = GD.Load<Texture2D>("res://Assets/ui/ui_icons.png");
            RegionRect = new Rect2(64, 0, 32, 32);
        }
        else
        {
            Texture = GD.Load<Texture2D>("res://Assets/sprites/dungeon_props.png");
            int index = Kind == ItemKind.Chest ? 1 : Kind == ItemKind.Barrel ? 2 : 3;
            RegionRect = new Rect2(index * 32, 0, 32, 32);
        }

        if (Kind == ItemKind.Barrel)
            AddToGroup("breakables");
    }

    public override void _PhysicsProcess(double delta)
    {
        if (used || Kind == ItemKind.Barrel)
            return;

        // Пока игра в меню или на паузе, предметы не срабатывают
        if (GetTree().GetFirstNodeInGroup("hero") is not Hero hero || !hero.IsPhysicsProcessing())
            return;

        if (GlobalPosition.DistanceTo(hero.GlobalPosition) > 36.0f)
        {
            warned = false;
            return;
        }

        if (Kind == ItemKind.Crystal)
        {
            hero.Empower(8.0f);
            Say("Сила меча! 8 секунд");
            Use();
            QueueFree();
        }
        else if (hero.Health < 5)
        {
            int amount = Kind == ItemKind.Chest ? 2 : 1;
            hero.Heal(amount);
            Say($"+{amount} HP");
            Use();

            if (Kind == ItemKind.Chest)
                Modulate = new Color(0.4f, 0.4f, 0.4f); // пустой сундук
            else
                QueueFree();
        }
        else if (!warned)
        {
            warned = true;
            Say("Здоровье полное");
        }
    }

    public void Break()
    {
        if (used) return;

        used = true;
        RemoveFromGroup("breakables");
        Sfx.Play(this, "break");

        if (HasHeart)
            GetParent().AddChild(new Item { Kind = ItemKind.Heart, Position = Position });

        QueueFree();
    }

    private void Use()
    {
        used = true;
        Sfx.Play(this, "pickup");
    }

    // Всплывающая подпись над предметом
    private void Say(string text)
    {
        Label label = new Label { Text = text, ZIndex = 5 };
        label.Position = new Vector2(Mathf.Clamp(Position.X - 60, 70, 760), Position.Y - 36);
        label.AddThemeFontSizeOverride("font_size", 16);
        label.AddThemeColorOverride("font_color", new Color("#f6d78b"));
        label.AddThemeColorOverride("font_outline_color", Colors.Black);
        label.AddThemeConstantOverride("outline_size", 6);
        GetParent().AddChild(label);

        Tween tween = label.CreateTween();
        tween.TweenProperty(label, "position:y", label.Position.Y - 24, 0.9);
        tween.TweenCallback(Callable.From(label.QueueFree));
    }
}
