static func pressed(animation_player3: AnimationPlayer) -> void:
	animation_player3.play("pressed")

static func hovered(animation_player2: AnimationPlayer, animation_player3: AnimationPlayer) -> void:
	animation_player2.play("hovered")
	await animation_player2.get_tree().create_timer(0.1).timeout
	animation_player3.play("icon_show")

static func left(animation_player2: AnimationPlayer, animation_player3: AnimationPlayer) -> void:
	animation_player2.play("mouse_left")
	animation_player3.play("icon_hide")
