using Godot;
using System;
using Core.Autoloads;
using UI.Components;
using System.Threading.Tasks;
using UI.Scenes;

namespace Helpers
{
    public partial class ChannelHandler : Control
    {
        [Export] Control ChannelsGrid;
        [Export] Control EmptyChannelsGrid;
        [Export] SystemMenu SystemMenu;

        public static ChannelHandler Instance { get; private set; }

        // Variables for the "Channel Dragging" feature

        // If the Hovered control is being dragged
        public bool IsDragging = false;

        // Drag offset for correct dragging
        private Vector2 _dragOffset = Vector2.Zero;

        // Mouse delta for tracking mouse movements
        private Vector2 _mouseDelta;
        private Vector2 _originalPosition;

        // Dragged conrol reference node
        private ChannelButton _draggedControl;
        private Control _hoveredControl2;

        private bool _wasFastDragging = false;
        private bool _wasNormalDragging = false;
        private bool _isSnapping = false;
        private bool _coolDown = false;
        private float _dragSpeed = 0;
        private bool modifierReleased;
        // Input function for Channel Dragging
        public override void _Input(InputEvent @event)
        {
            bool dragPressed = @event.IsActionPressed("channel_drag");
            bool modifierPressed = @event.IsActionPressed("channel_drag_modifier");

            bool dragReleased = @event.IsActionReleased("channel_drag");
            modifierReleased = @event.IsActionReleased("channel_drag_modifier");

            // Begin drag when both actions are held
            if (!IsDragging && !_coolDown &&
                (dragPressed || modifierPressed))
            {
                if (Input.IsActionPressed("channel_drag") &&
                    Input.IsActionPressed("channel_drag_modifier"))
                {
                    BeginDrag();
                }

                return;
            }

            // Release either button to end dragging
            if (IsDragging && (dragReleased || modifierReleased))
            {
                EndDrag();
            }
        }

        public async override void _Ready()
        {
            await ToSignal(GetTree().CreateTimer(1), SceneTreeTimer.SignalName.Timeout);
            Instance = this;
        }

        public override void _Process(double delta)
        {
            if (!IsDragging) return;
            UpdateDrag();
        }

        public void CheckEmptyChannelState()
        {
            var channels = ChannelsGrid.GetChildren();
            var emptySlots = EmptyChannelsGrid.GetChildren();

            foreach (Node node in emptySlots)
            {
                if (node is EmptyChannel emptySlot)
                {
                    emptySlot.MouseBehaviorRecursive = MouseBehaviorRecursiveEnum.Enabled;
                }
            }

            foreach (Node node in channels)
            {
                if (node is ChannelButton channelBtn && !channelBtn.EmptyChannelActive)
                {
                    int index = channelBtn.SlotIndex;
                    if (index >= 0 && index < emptySlots.Count && emptySlots[index] is EmptyChannel matchingSlot)
                    {
                        matchingSlot.MouseBehaviorRecursive = MouseBehaviorRecursiveEnum.Disabled;
                    }
                }
            }
        }

        public void ResetState()
        {
            SoundManager.Instance.StopSound("Dragging");
            _mouseDelta = Vector2.Zero;
            Cursor.Instance.MoveToCursor = true;
            _draggedControl.MouseBehaviorRecursive = MouseBehaviorRecursiveEnum.Enabled;
            _draggedControl.ToggleDraggingSprite(false);

            foreach (ChannelButton child in ChannelsGrid.GetChildren())
            {
                if (!child.Dragging)
                {
                    child.AnimPlayer2.PlayBackwards("ChannelButton/GreyedOut");
                    child.ShowPopup = true;
                    child.ShowChannelHover = true;
                }
            }

            foreach (EmptyChannel child in EmptyChannelsGrid.GetChildren())
            {
                child.ShowPopup = true;
                child.ShowChannelHover = false;
            }

            CoolDown(0.7f);
            IsDragging = false;
            _draggedControl.Dragging = false;
            _draggedControl = null;
        }

        private void UpdateCursorPosition()
        {
            if (_draggedControl == null) return;

            Cursor.Instance.GlobalPosition = new Vector2(
                _draggedControl.GlobalPosition.X - 10 + (_draggedControl.Size.X / 2.0f),
                _draggedControl.GlobalPosition.Y - 30 + (_draggedControl.Size.Y / 2.0f)
            );


        }

        public async Task CoolDown(float delay = 1)
        {
            _coolDown = true;
            await ToSignal(GetTree().CreateTimer(delay), SceneTreeTimer.SignalName.Timeout);
            _coolDown = false;
        }

        private void BeginDrag()
        {
            GetViewport().SetInputAsHandled();
            Control hovered = GetViewport().GuiGetHoveredControl();

            if (hovered is not ChannelButton channelBtn)
                return;

            _draggedControl = channelBtn;
            _draggedControl.Dragging = true;
            _originalPosition = channelBtn.Position;
            channelBtn.PopupBoxManager.Remove(channelBtn.buttonCenter);

            foreach (ChannelButton child in ChannelsGrid.GetChildren())
            {
                if (!child.Dragging) {
                    child.ShowPopup = false;
                    child.ShowChannelHover = false;
                    child.AnimPlayer2.Play("ChannelButton/GreyedOut");
                };
            }

            foreach (EmptyChannel child in EmptyChannelsGrid.GetChildren())
            {
                child.ShowPopup = false;
                child.ShowChannelHover = true;
            }

            channelBtn.MouseBehaviorRecursive = MouseBehaviorRecursiveEnum.Disabled;
            channelBtn.ToggleDraggingSprite(true);
            channelBtn.EmptyChannelActive = true;
            CheckEmptyChannelState();

            _dragOffset = -(_draggedControl.Size / 2.0f);

            IsDragging = true;
            _draggedControl.TopLevel = true;

            //HACKK!! Change dragged control's GlobalPosition being changed by lerp first
            _draggedControl.GlobalPosition = GetGlobalMousePosition() + _dragOffset;

            Cursor.Instance.MoveToCursor = false;
            SoundManager.Instance.PlaySound("ChannelMove");
        }

        private void UpdateDrag()
        {
            if (_draggedControl == null) return;

            Vector2 target = GetGlobalMousePosition() + _dragOffset;
            float weight = Cursor.Instance.CursorWeight *
                           (float)GetProcessDeltaTime();

            _draggedControl.GlobalPosition =
                _draggedControl.GlobalPosition.Lerp(target, weight);

            _hoveredControl2 = GetViewport().GuiGetHoveredControl();
            UpdateCursorPosition();
        }

        private void EndDrag()
        {
            if (_draggedControl == null)
                return;
            if (_draggedControl is not ChannelButton channelBtn)
                return;

            if (_hoveredControl2 is EmptyChannel emptySlot)
            {
                _draggedControl.TopLevel = false;
                _draggedControl.GlobalPosition = emptySlot.GlobalPosition;
                ChannelManager.Instance.SaveChannel(
                    key: _draggedControl.GetMeta("key").AsString(),
                    author: _draggedControl.GetMeta("author").AsString(),
                    version: _draggedControl.GetMeta("version").AsSingle(),
                    path: _draggedControl.GetMeta("path").AsString(),
                    position: _draggedControl.Position,
                    id: _draggedControl.GetMeta("id").AsString(),
                    Moving: true
                );

                channelBtn.SlotIndex = emptySlot.GetIndex();
                GD.Print(channelBtn.SlotIndex);
                channelBtn.AnimPlayer.Stop();
                channelBtn.AnimPlayer.Play("ChannelButton/Moved");

                SoundManager.Instance.PlaySound("ChannelMove2");
                SoundManager.Instance.PlaySound("ChannelMoved");
            }
            else
            {
                _draggedControl.TopLevel = false;
                _draggedControl.Position = _originalPosition;
                SoundManager.Instance.PlaySound("Wrong");
                CoolDown(4f);
            }

            ResetState();
            channelBtn.EmptyChannelActive = false;
            CheckEmptyChannelState();
        }
    }
}
