extends Node3D

const PLAYER_SCRIPT = preload("res://scripts/player_driver.gd")

var player: CharacterBody3D
var camera: Camera3D
var hud: CanvasLayer
var speed_label: Label
var touch_controls: Control
var driving := false
var car: CharacterBody3D
var cash := 0.0

func _ready() -> void:
	_build_environment()
	_build_city()
	_build_player()
	_build_car()
	_build_hud()

func _build_environment() -> void:
	var world_env := WorldEnvironment.new()
	var env := Environment.new()
	env.background_mode = Environment.BG_SKY
	env.sky = Sky.new()
	env.sky.sky_material = ProceduralSkyMaterial.new()
	env.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	env.ambient_light_color = Color(0.48, 0.55, 0.78)
	env.ambient_light_energy = 0.7
	env.tonemap_mode = Environment.TONE_MAPPER_FILMIC
	world_env.environment = env
	add_child(world_env)
	var sun := DirectionalLight3D.new()
	sun.rotation_degrees = Vector3(-48, -28, 0)
	sun.light_energy = 1.25
	add_child(sun)

func _mat(color: Color, emission := Color.BLACK) -> StandardMaterial3D:
	var m := StandardMaterial3D.new()
	m.albedo_color = color
	if emission != Color.BLACK:
		m.emission_enabled = true
		m.emission = emission
		m.emission_energy_multiplier = 1.6
	return m

func _box(parent: Node3D, pos: Vector3, size: Vector3, material: Material) -> MeshInstance3D:
	var mesh := BoxMesh.new()
	mesh.size = size
	var node := MeshInstance3D.new()
	node.mesh = mesh
	node.material_override = material
	node.position = pos
	parent.add_child(node)
	return node

func _build_city() -> void:
	var asphalt := _mat(Color(0.075, 0.085, 0.12))
	var sidewalk := _mat(Color(0.42, 0.43, 0.46))
	var sand := _mat(Color(0.78, 0.63, 0.42))
	var ocean := _mat(Color(0.015, 0.22, 0.38))
	var neon_pink := _mat(Color(0.8, 0.15, 0.48), Color(0.8, 0.08, 0.34))
	var neon_cyan := _mat(Color(0.05, 0.65, 0.8), Color(0.02, 0.5, 0.9))
	_box(self, Vector3(0, -0.35, 0), Vector3(240, 0.5, 240), sand)
	_box(self, Vector3(0, -0.27, 28), Vector3(240, 0.16, 18), ocean)
	_box(self, Vector3(0, -0.22, 4), Vector3(240, 0.12, 12), sidewalk)
	for x in [-90, -45, 0, 45, 90]:
		_box(self, Vector3(x, -0.12, -32), Vector3(13, 0.2, 180), asphalt)
	for z in [-90, -45, 0, 45, 90]:
		_box(self, Vector3(0, -0.12, z), Vector3(180, 0.2, 13), asphalt)
	for x in range(-5, 6):
		for z in range(-5, 6):
			if abs(x) < 2 and abs(z) < 2:
				continue
			var h := 8.0 + float((abs(x * 7 + z * 3) % 5)) * 3.2
			var w := 13.0 + float((abs(x + z * 2) % 3)) * 3.0
			var building := _box(self, Vector3(x * 36.0, h * 0.5, z * 36.0), Vector3(w, h, w), _mat(Color(0.10 + float(abs(x) % 3) * 0.04, 0.12, 0.22)))
			building.name = "Hotel_Block"
			_box(self, Vector3(x * 36.0, h + 0.12, z * 36.0), Vector3(w * 0.7, 0.18, 0.18), neon_pink if (x + z) % 2 == 0 else neon_cyan)
	for i in range(18):
		var px := -105.0 + i * 12.0
		_box(self, Vector3(px, 2.0, 11), Vector3(0.18, 4.0, 0.18), _mat(Color(0.12, 0.13, 0.17)))
		var lamp := _box(self, Vector3(px, 4.0, 11), Vector3(1.0, 0.18, 0.5), neon_cyan)
		lamp.name = "Promenade_Light"

func _build_player() -> void:
	player = CharacterBody3D.new()
	player.name = "Arin"
	player.position = Vector3(0, 1, -8)
	add_child(player)
	var capsule := CapsuleMesh.new()
	capsule.radius = 0.42
	capsule.height = 1.8
	var body := MeshInstance3D.new()
	body.mesh = capsule
	body.material_override = _mat(Color(0.04, 0.42, 0.48))
	body.position.y = 0.9
	player.add_child(body)
	var head := MeshInstance3D.new()
	var head_mesh := SphereMesh.new()
	head_mesh.radius = 0.27
	head.mesh = head_mesh
	head.material_override = _mat(Color(0.72, 0.49, 0.34))
	head.position.y = 1.95
	player.add_child(head)
	var collision := CollisionShape3D.new()
	var shape := CapsuleShape3D.new()
	shape.radius = 0.42
	shape.height = 1.8
	collision.shape = shape
	collision.position.y = 0.9
	player.add_child(collision)
	camera = Camera3D.new()
	camera.position = Vector3(0, 4.2, 7.5)
	camera.rotation_degrees = Vector3(-18, 0, 0)
	camera.current = true
	player.add_child(camera)

func _build_car() -> void:
	car = CharacterBody3D.new()
	car.name = "Starter_Coupe"
	car.position = Vector3(5, 0.55, -8)
	add_child(car)
	_box(car, Vector3(0, 0.35, 0), Vector3(2.2, 0.65, 4.1), _mat(Color(0.04, 0.13, 0.22)))
	_box(car, Vector3(0, 0.9, -0.15), Vector3(1.7, 0.65, 1.8), _mat(Color(0.08, 0.28, 0.38)))
	for x in [-1.0, 1.0]:
		for z in [-1.35, 1.35]:
			var wheel := MeshInstance3D.new()
			var wm := CylinderMesh.new()
			wm.top_radius = 0.38
			wm.bottom_radius = 0.38
			wm.height = 0.22
			wheel.mesh = wm
			wheel.rotation_degrees.z = 90
			wheel.position = Vector3(x, 0.1, z)
			wheel.material_override = _mat(Color(0.018, 0.02, 0.03))
			car.add_child(wheel)

func _build_hud() -> void:
	hud = CanvasLayer.new()
	add_child(hud)
	var panel := ColorRect.new()
	panel.color = Color(0.015, 0.025, 0.06, 0.78)
	panel.position = Vector2(18, 18)
	panel.size = Vector2(300, 76)
	hud.add_child(panel)
	var title := Label.new()
	title.text = "NEONCITY  •  COASTAL DISTRICT"
	title.position = Vector2(32, 25)
	title.add_theme_color_override("font_color", Color(0.2, 0.9, 1))
	hud.add_child(title)
	speed_label = Label.new()
	speed_label.text = "ON FOOT  •  $0"
	speed_label.position = Vector2(32, 53)
	speed_label.add_theme_font_size_override("font_size", 18)
	hud.add_child(speed_label)
	touch_controls = Control.new()
	touch_controls.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	hud.add_child(touch_controls)
	_add_touch_button("▲", Vector2(90, -145), Vector2(78, 78), Vector2(0, 1), "move")
	_add_touch_button("◀", Vector2(18, -65), Vector2(68, 68), Vector2(0, 1), "left")
	_add_touch_button("▶", Vector2(162, -65), Vector2(68, 68), Vector2(0, 1), "right")
	_add_touch_button("DRIVE", Vector2(-190, -145), Vector2(150, 68), Vector2(1, 1), "drive")
	_add_touch_button("GAS", Vector2(-190, -70), Vector2(88, 62), Vector2(1, 1), "gas")
	_add_touch_button("BRAKE", Vector2(-95, -70), Vector2(88, 62), Vector2(1, 1), "brake")

func _add_touch_button(label_text: String, offset: Vector2, size: Vector2, anchor: Vector2, action: String) -> void:
	var b := Button.new()
	b.text = label_text
	b.size = size
	b.position = offset
	b.anchor_left = anchor.x
	b.anchor_right = anchor.x
	b.anchor_top = anchor.y
	b.anchor_bottom = anchor.y
	b.offset_left = offset.x
	b.offset_right = offset.x + size.x
	b.offset_top = offset.y
	b.offset_bottom = offset.y + size.y
	b.modulate = Color(0.55, 0.9, 1, 0.85)
	b.pressed.connect(func(): _on_control(action))
	touch_controls.add_child(b)

func _on_control(action: String) -> void:
	if action == "drive":
		driving = not driving
		if driving:
			player.visible = false
			player.position = car.position + Vector3(0, 0.4, 0)
		else:
			player.visible = true
			player.position = car.position + Vector3(2.5, 0, 0)
	elif action == "move" and not driving:
		player.velocity.z = -5.0
	elif action == "gas" and driving:
		car.velocity.z = -12.0
	elif action == "brake" and driving:
		car.velocity.z = 0.0
	elif action == "left" and driving:
		car.rotation.y += 0.12
	elif action == "right" and driving:
		car.rotation.y -= 0.12

func _physics_process(delta: float) -> void:
	if driving:
		car.move_and_slide()
		camera.global_position = camera.global_position.lerp(car.global_position + Vector3(0, 4.2, 7.5).rotated(Vector3.UP, car.rotation.y), delta * 4.0)
		camera.look_at(car.global_position + Vector3(0, 1, 0))
		speed_label.text = "SPEED  %03d KM/H  •  $%d" % [int(car.velocity.length() * 3.6), int(cash)]
	else:
		player.move_and_slide()
		camera.global_position = camera.global_position.lerp(player.global_position + Vector3(0, 4.2, 7.5), delta * 4.0)
		camera.look_at(player.global_position + Vector3(0, 1, 0))
		speed_label.text = "ON FOOT  •  $%d" % int(cash)
