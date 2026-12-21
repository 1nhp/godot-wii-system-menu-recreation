using Godot;
using Core.Autoloads;

public partial class RecolorableSprite : TextureRect
{
	[Export] private string _color = "Accent";

	public override void _Ready()
	{
		if (string.IsNullOrWhiteSpace(_color)) _color = "Accent";
		ReplaceColor(_color);
	}

	public override void _Process(double delta)
	{
		if (Engine.IsEditorHint())
		{
			ReplaceColor(_color);
		}
	}

	public void ReplaceColor(string colorKey)
	{
		if (string.IsNullOrWhiteSpace(colorKey))
		{
			GD.PushError("RecolorableSprite.cs: Could not replace color because the color name is empty.");
			return;
		}

		if (Globals.Instance?.Colors == null)
		{
			GD.PushError("RecolorableSprite.cs: Globals.Instance or Colors database is not initialized.");
			return;
		}

		ColorsData colorData = Globals.Instance.Colors[colorKey];
		if (colorData == null)
		{
			GD.PushError($"RecolorableSprite.cs: Color key '{colorKey}' was not found in ColorsDB.");
			return;
		}

		Modulate = colorData.color;
	}
}
