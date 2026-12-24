using Godot;

public static class Sfx
{
	public static void Play(Node owner, string name)
	{
		var player = new AudioStreamPlayer { Stream = GD.Load<AudioStream>($"res://assets/audio/{name}.wav"), VolumeDb = -8f };
		owner.GetTree().Root.AddChild(player);
		player.Finished += player.QueueFree;
		player.Play();
	}
}
