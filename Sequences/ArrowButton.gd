static func pressed():
	print("clicked");
	
static func hovered(animation_player2: AnimationPlayer):
	SoundManager.PlaySound("ButtonHover", 1, 1, false)
	animation_player2.play("hovered");

static func left(animation_player2: AnimationPlayer):
	animation_player2.play("mouse_left");
