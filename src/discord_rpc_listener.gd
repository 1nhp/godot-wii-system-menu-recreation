extends Node

# Called when the node enters the scene tree for the first time.
func _ready() -> void:
	var presence := DiscordRichPresence.new()
	presence.app_id = "1299080485431021639"
	add_child(presence)
	presence.set_activity(
		{
			"details": ProjectSettings.get_setting("application/config/version"), 
			"state": "In System Menu"
		})
