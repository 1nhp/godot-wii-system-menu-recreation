using Godot;
using Helpers;
using UI.Components;

namespace UI.Managers;

public partial class PopupBoxManager : Node
{
    public PopupBox _popupBoxNode;

    public void Create(Vector2 position = default, string popupText = "TEST")
    {
        if (IsInstanceValid(_popupBoxNode)) return;

        _popupBoxNode = ObjectHelper.Create<PopupBox>(
            "Popup",
            position,
            GetTree().CurrentScene.GetPath()
        );
        _popupBoxNode.PopupText = popupText;
        _popupBoxNode.Update();
    }

    public void Remove()
    {
        if (!IsInstanceValid(_popupBoxNode)) return;

        _popupBoxNode.AnimPlayer.Play("PopupBox/Hide");
        _popupBoxNode = null;
    }
}
