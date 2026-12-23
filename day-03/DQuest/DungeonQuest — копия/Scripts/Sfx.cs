using Godot;

// Проигрывает короткий звук и сам удаляет плеер
public static class Sfx
{
    public static void Play(Node owner, string name)
    {
        AudioStreamPlayer player = new AudioStreamPlayer();
        player.Stream = GD.Load<AudioStream>($"res://Assets/audio/{name}.wav");
        player.VolumeDb = -6.0f;
        owner.GetTree().Root.AddChild(player);
        player.Finished += player.QueueFree;
        player.Play();
    }
}
