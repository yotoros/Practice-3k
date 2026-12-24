extends Node2D
# Клиентский скрипт: двигает своего игрока и вызывает действие (прыжок) через RPC.

var speed := 200.0


func _enter_tree() -> void:
	# Имя узла равно id пира, поэтому authority одинаковый на всех машинах.
	# Позицию синхронизирует клиент-владелец.
	set_multiplayer_authority(name.to_int())


func _ready() -> void:
	var config := ConfigFile.new()
	if config.load("res://config/settings.cfg") == OK:
		speed = config.get_value("player", "move_speed", speed)
	$Label.text = "id " + name
	if is_multiplayer_authority():
		# Стартовую точку задаёт владелец, потому что позицию синхронизирует он
		position = Vector2(200 if name == "1" else 440, 260)
	$Sprite2D.modulate = Color.from_hsv(fmod(name.to_int() * 0.37, 1.0), 0.6, 1.0)


func _process(delta: float) -> void:
	if not is_multiplayer_authority():
		return
	var input := Vector2(
		Input.get_axis("ui_left", "ui_right"),
		Input.get_axis("ui_up", "ui_down")).limit_length(1.0)
	position += input * speed * delta
	position = position.clamp(Vector2(20, 100), Vector2(620, 460))
	if Input.is_action_just_pressed("ui_accept"):
		jump.rpc()


@rpc("any_peer", "call_local", "reliable")
func jump() -> void:
	# Прыгать может только владелец этого игрока
	var sender := multiplayer.get_remote_sender_id()
	if sender != get_multiplayer_authority():
		push_warning("Rejected jump from peer %d" % sender)
		return
	print("Jump of player %s seen by peer %d" % [name, multiplayer.get_unique_id()])
	var tween := create_tween()
	tween.tween_property($Sprite2D, "position:y", -40.0, 0.15)
	tween.tween_property($Sprite2D, "position:y", 0.0, 0.15)
