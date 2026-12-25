using Core.Autoloads;
using Godot;
namespace UI.Components;

public partial class Cursor : Control
{
    [Export] private Label PlayerNumber { get; set; }
    [Export] private Label PlayerNumberGrabbed { get; set; }

    [Export] private TextureRect CursorSprite { get; set; }
    [Export] private TextureRect CursorShadowSprite { get; set; }

    [Export] private TextureRect CursorGrabbedSprite { get; set; }
    [Export] private TextureRect CursorGrabbedShadowSprite { get; set; }
    [Export] private AnimationTree _animationTree { get; set; }
    [Export] public bool Animating { get; set; }
    [Export] public bool MoveToCursor { get; set; }

    [Export] public float CursorWeight { get; set; } = 26f;

    private bool _holding;
    private float _targetRotation;

    public static Cursor Instance { get; set; }

    [Export] public CursorColorsDB Colors { get; set; }
    [Export] public CursorColorData ColorResource;
    [Export] public string Color { get; set; }

    [Export] public bool CanAnimate { get; set; }


    public async override void _Ready()
    {
        Instance = this;
        Input.MouseMode = Input.MouseModeEnum.Hidden;
        Position = GetViewport().GetMousePosition();
        ReplaceColor(Color);

        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        SceneManager.Instance.SceneChanged += _onSceneChanged;

    }

    private Vector2 _mouseDelta;

    public async override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed)
        {
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            Control focusedControl = GetViewport().GuiGetFocusOwner();

            if (focusedControl != null && focusedControl.Name == "LineEdit")
            {
                CanAnimate = false;
            }
            else
            {
                CanAnimate = true;
            }
        }

        if (@event is InputEventMouseMotion motion)
        {
            _mouseDelta = motion.Relative;
        }
        else
        {
            _mouseDelta = Vector2.Zero;
        }

        if (@event.IsActionPressed("cursor_dance") && !@event.IsEcho() && CanAnimate)
        {
            ToggleAnimation("Dance");
        }

        if (@event.IsActionPressed("a", allowEcho: false) || @event.IsActionReleased("a"))
        {
            Vector2 canvasPos = GetGlobalTransformWithCanvas().Origin;
            Vector2 windowPos = GetViewport().GetFinalTransform() * canvasPos;

            var clickEvent = new InputEventMouseButton
            {
                ButtonIndex = MouseButton.Left,
                Pressed = @event.IsActionPressed("a"),
                Position = windowPos,
                GlobalPosition = windowPos
            };

            Input.ParseInputEvent(clickEvent);
        }

        if (@event.IsActionPressed("b", allowEcho: false) || @event.IsActionReleased("b"))
        {
            Vector2 canvasPos = GetGlobalTransformWithCanvas().Origin;
            Vector2 windowPos = GetViewport().GetFinalTransform() * canvasPos;

            var clickEvent = new InputEventMouseButton
            {
                ButtonIndex = MouseButton.Right,
                Pressed = @event.IsActionPressed("b"),
                Position = windowPos,
                GlobalPosition = windowPos
            };

            Input.ParseInputEvent(clickEvent);
        }

    }


    private Tween _animTween;
    public void ToggleAnimation(string animationName = "Dance")
    {
        SoundManager.Instance.PlaySound("Click");
        Animating = !Animating;

        _animTween?.Kill();

        _animTween = CreateTween();
        _animTween.TweenProperty(_animationTree,
                "parameters/" + animationName + "Blend/blend_amount",
                Animating ? 1f : 0f,
                0.25f
            ).SetTrans(Tween.TransitionType.Quad)
            .SetEase(Tween.EaseType.InOut);


        float blendVal = (float)_animationTree.Get("parameters/" + animationName + "Blend/blend_amount");
        if (blendVal < 0.1)
        {
            _animationTree.Set("parameters/" + animationName + "TimeSeek/seek_request", 0.0);
        }
    }

    public override void _Process(double delta)
    {
        // Move cursor with controller
        float speed = 600.0f;
        Vector2 inputDir = Input.GetVector("cursor_left", "cursor_right", "cursor_up", "cursor_down");

        if (inputDir != Vector2.Zero)
        {
            Viewport viewport = GetViewport();
            Vector2 currentPos = viewport.GetMousePosition();
            Vector2 nextPos = currentPos + inputDir * speed * (float)delta;

            Rect2 visibleRect = viewport.GetVisibleRect();
            nextPos = nextPos.Clamp(Vector2.Zero, visibleRect.Size);
            viewport.WarpMouse(nextPos);
        }


        if (MoveToCursor)
        {
            Position = Position.Lerp(GetViewport().GetMousePosition(), CursorWeight * (float)delta);
        }

        _holding = Input.IsActionPressed("mouse_left");

        if (_holding)
        {
            CursorGrabbedSprite.Show();
            CursorGrabbedSprite.Texture = GD.Load<Texture2D>("res://Assets/Sprites/Cursor/CursorGrabbed.svg");
            CursorGrabbedShadowSprite.Show();
            CursorGrabbedShadowSprite.Texture = GD.Load<Texture2D>("res://Assets/Sprites/Cursor/CursorGrabbedMasked.svg");
            CursorSprite.Hide();
            CursorSprite.Texture = null;
            CursorShadowSprite.Hide();
            CursorShadowSprite.Texture = null;
        }
        else
        {
            CursorGrabbedSprite.Hide();
            CursorGrabbedSprite.Texture = null;
            CursorGrabbedShadowSprite.Hide();
            CursorGrabbedShadowSprite.Texture = null;
            CursorSprite.Show();
            CursorSprite.Texture = GD.Load<Texture2D>("res://Assets/Sprites/Cursor/CursorNormal.svg");
            CursorShadowSprite.Show();
            CursorShadowSprite.Texture = GD.Load<Texture2D>("res://Assets/Sprites/Cursor/CursorNormalMasked.svg");
        }

        _targetRotation = _holding
            ? Mathf.Clamp(_mouseDelta.X * 0.04f + _mouseDelta.Y * 0.04f, -1f, 10f)
            : 0f;
        Rotation = Mathf.LerpAngle(Rotation, _targetRotation, 12f * (float)delta);
    }


    public void ReplaceColor(string color)
    {
        var colorPath = Colors[color];
        if (colorPath == null) return;

        var newColor = ResourceLoader.Load<CursorColorData>(colorPath, "", ResourceLoader.CacheMode.Ignore);

        SetCursorShader(CursorSprite, newColor);
        SetCursorShader(CursorGrabbedSprite, newColor);

        PlayerNumber.AddThemeColorOverride("font_color", newColor.TextColor);
        PlayerNumberGrabbed.AddThemeColorOverride("font_color", newColor.TextColor);
    }

    public void UnloadColor()
    {
        ColorResource.Gradient = null;
        ColorResource = null;
    }

    private void _onSceneChanged(Node newScene)
    {
        UnloadColor();
    }

    private static void ClearCursorShader(TextureRect cursor)
    {
        if (cursor.Material is not ShaderMaterial shaderMaterial)
            return;

        shaderMaterial.SetShaderParameter("gradient_texture", default);
    }

    private static void SetCursorShader(TextureRect cursor, CursorColorData color)
    {
        if (cursor.Material is not ShaderMaterial shaderMaterial)
            return;

        shaderMaterial.SetShaderParameter(
            "replacement_color",
            color.ReplacementColor
        );

        shaderMaterial.SetShaderParameter(
            "gradient_texture",
            color.Gradient
        );
    }
}
