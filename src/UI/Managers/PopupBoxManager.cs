using Godot;
using Helpers;
using UI.Components;

namespace UI.Managers;

public partial class PopupBoxManager : Node
{
    public PopupBox _popupBoxNode;

    public async void Create(Vector2 position = default, string popupText = "TEST")
    {
        if (IsInstanceValid(_popupBoxNode)) return;

        _popupBoxNode = ObjectHelper.Create<PopupBox>(
            "Popup",
            default,
            GetParent().GetPath()
        );

        _popupBoxNode.PopupText = popupText;
        _popupBoxNode.Update();

        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        _popupBoxNode.Container.Position = position - (_popupBoxNode.Container.Size / 2.0f);
    }


    public async void Remove(Vector2 position)
    {
        if (!IsInstanceValid(_popupBoxNode)) return;

        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        _popupBoxNode.Container.Position = position - (_popupBoxNode.Container.Size / 2.0f);

        _popupBoxNode.AnimPlayer.Play("PopupBox/Hide");
    }
}
