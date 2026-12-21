using Godot;
namespace Core.Autoloads;

public partial class SoundManager : Node
{
    public static SoundManager Instance { get; private set; }

    public override void _Ready()
    {
        Instance = this;
    }

    public void PlaySound(
        NodePath node,
        float minPitch = 1f,
        float maxPitch = 1f,
        bool randomPitch = false,
        bool oneSound = false)
    {
        var soundNode = GetNodeOrNull(node);

        switch (soundNode)
        {
            case AudioStreamPlayer player:
                if (player.Playing && oneSound == true)
                    return;

                Play(player, minPitch, maxPitch, randomPitch);
                break;

            case AudioStreamPlayer2D player2D:
                if (player2D.Playing && oneSound == true)
                    return;

                Play(player2D, minPitch, maxPitch, randomPitch);
                break;
        }
    }

    public void StopSound(NodePath node)
    {
        var soundNode = GetNodeOrNull(node);

        switch (soundNode)
        {
            case AudioStreamPlayer player:
                player.Stop();
                break;

            case AudioStreamPlayer2D player2D:
                player2D.Stop();
                break;
        }
    }

    public void ChangeSoundPosition(NodePath node, float position)
    {
        var soundNode = GetNodeOrNull(node);

        switch (soundNode)
        {
            case AudioStreamPlayer player:
                player.Seek(position);
                break;

            case AudioStreamPlayer2D player2D:
                player2D.Seek(position);
                break;
        }
    }

    public void ChangeSound2DPosition(NodePath node, Vector2 position)
    {
        var soundNode = GetNodeOrNull(node);

        switch (soundNode)
        {
            case AudioStreamPlayer2D player2D:
                player2D.GlobalPosition = position;
                break;
        }
    }

    public void ChangeSoundVolume(NodePath node, float volume)
    {
        var soundNode = GetNodeOrNull(node);

        switch (soundNode)
        {
            case AudioStreamPlayer player:
                player.VolumeLinear = volume;
                break;

            case AudioStreamPlayer2D player2D:
                player2D.VolumeLinear = volume;
                break;
        }
    }

    private static void Play(
        AudioStreamPlayer player,
        float minPitch,
        float maxPitch,
        bool randomPitch)
    {
        if (randomPitch)
            player.PitchScale = (float)GD.RandRange(minPitch, maxPitch);

        player.Play();
    }

    private static void Play(
        AudioStreamPlayer2D player,
        float minPitch,
        float maxPitch,
        bool randomPitch)
    {
        if (randomPitch)
            player.PitchScale = (float)GD.RandRange(minPitch, maxPitch);

        player.Play();
    }
}
