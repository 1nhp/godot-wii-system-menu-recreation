using Godot;
using System;
namespace Core.Autoloads;

public partial class MusicManager : Node
{
    public static MusicManager Instance { get; private set; }

    [Signal]
    public delegate void OnMusicFinishedEventHandler(string id = "");

    public override void _Ready()
    {
        Instance = this;
    }

    public void PlayMusic(NodePath node)
    {
        var soundNode = GetNodeOrNull(node);

        switch (soundNode)
        {
            case AudioStreamPlayer player:
                if (player.Playing)
                    return;

                Play(player);

                Action onFinished = null;
                onFinished = () =>
                {
                    player.Finished -= onFinished;
                    _onPlayerFinishedPlaying(player.Name);
                };

                player.Finished += onFinished;

                break;

            default:
                GD.PushWarning(
                    $"MusicManager W001: No compatible audio player found at '{node}'."
                );
                break;
        }
    }

    private void _onPlayerFinishedPlaying(string id)
    {
        EmitSignal(SignalName.OnMusicFinished, id);
    }

    public void StopMusic(NodePath node)
    {
        var musicNode = GetNodeOrNull(node);

        switch (musicNode)
        {
            case AudioStreamPlayer player:
                player.Stop();
                break;
        }
    }


    Tween MusicVolume;

    public void ChangeMusicVolume(NodePath node, float volume, bool fade = false)
    {
        var musicNode = GetNodeOrNull(node);

        switch (musicNode)
        {
            case AudioStreamPlayer player:
                if (!fade)
                {
                    player.VolumeLinear = volume;
                }
                else
                {
                    MusicVolume?.Kill();
                    MusicVolume = CreateTween();
                    MusicVolume.TweenProperty(player, "volume_linear", volume, 2.0);
                }
                break;
        }
    }

    public void PauseMusic(NodePath node, bool pause)
    {
        var musicNode = GetNodeOrNull(node);

        switch (musicNode)
        {
            case AudioStreamPlayer player:
                player.StreamPaused = pause;
                break;
        }
    }

    private static void Play(AudioStreamPlayer player)
    {
        player.Play();
    }
}
