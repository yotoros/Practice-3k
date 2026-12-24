extends Node2D
# NetworkManager: создаёт сервер или клиента. Игроков спавнит и удаляет только сервер.

const PORT := 7777
const PLAYER := preload("res://scenes/player.tscn")

@onready var players: Node2D = $Players
@onready var status: Label = $UI/Status
@onready var menu: Control = $UI/Menu


func _ready() -> void:
	multiplayer.peer_connected.connect(_on_peer_connected)
	multiplayer.peer_disconnected.connect(_on_peer_disconnected)
	multiplayer.connected_to_server.connect(func(): _show("Connected, my id %d" % multiplayer.get_unique_id()))
	multiplayer.connection_failed.connect(func(): _reset("Connection failed"))
	multiplayer.server_disconnected.connect(func(): _reset("Server disconnected"))
	$UI/Menu/Host.pressed.connect(host_game)
	$UI/Menu/Join.pressed.connect(func(): join_game($UI/Menu/Ip.text))

	if "--server" in OS.get_cmdline_user_args():
		host_game()


func host_game() -> void:
	var peer := ENetMultiplayerPeer.new()
	var error := peer.create_server(PORT, 8)
	if error != OK:
		_show("Cannot host, error %d" % error)
		return
	multiplayer.multiplayer_peer = peer
	menu.hide()
	_show("Server on port %d" % PORT)
	_spawn(1)


func join_game(ip: String) -> void:
	var peer := ENetMultiplayerPeer.new()
	if peer.create_client(ip, PORT) != OK:
		_show("Cannot connect to " + ip)
		return
	multiplayer.multiplayer_peer = peer
	menu.hide()
	_show("Connecting to %s..." % ip)


func _spawn(id: int) -> void:
	var player := PLAYER.instantiate()
	player.name = str(id)
	players.add_child(player, true)


func _on_peer_connected(id: int) -> void:
	if multiplayer.is_server():
		_show("Peer connected: %d" % id)
		_spawn(id)


func _on_peer_disconnected(id: int) -> void:
	if not multiplayer.is_server():
		return
	_show("Peer disconnected: %d" % id)
	var player := players.get_node_or_null(str(id))
	if player:
		player.queue_free()


func _reset(text: String) -> void:
	multiplayer.multiplayer_peer = null
	for player in players.get_children():
		player.queue_free()
	menu.show()
	_show(text)


func _show(text: String) -> void:
	status.text = text
	print(text)
