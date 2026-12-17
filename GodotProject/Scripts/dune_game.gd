extends Node2D

const CELL := 64
const GRID_X := 9
const GRID_Y := 7
const ORIGIN := Vector2(32, 132)
const MOVE_BUTTON := Rect2(24, 624, 190, 68)
const BUILD_BUTTON := Rect2(230, 624, 220, 68)

var unit_cell := Vector2i(1, 3)
var selected := true
var credits := 100
var spice := [Vector2i(5, 2), Vector2i(6, 2), Vector2i(4, 5), Vector2i(7, 4)]
var message := "Tap a tile to move your unit and collect spice."
var moves_left := 0

func _ready() -> void:
    get_viewport().size_changed.connect(queue_redraw)
    queue_redraw()

func _draw() -> void:
    var size := get_viewport_rect().size
    draw_rect(Rect2(Vector2.ZERO, size), Color("#17130f"), true)
    draw_rect(Rect2(0, 0, size.x, 104), Color("#211a14"), true)
    draw_string(ThemeDB.fallback_font, Vector2(28, 43), "DUNE  /  TOUCH COMMAND", HORIZONTAL_ALIGNMENT_LEFT, -1, 27, Color("#f0d7a0"))
    draw_string(ThemeDB.fallback_font, Vector2(30, 82), "CREDITS: %d     SPICE: %d" % [credits, 4 - spice.size()], HORIZONTAL_ALIGNMENT_LEFT, -1, 20, Color("#e6b85c"))
    draw_string(ThemeDB.fallback_font, Vector2(560, 72), message, HORIZONTAL_ALIGNMENT_LEFT, 650, 17, Color("#e7dfd1"))

    for y in range(GRID_Y):
        for x in range(GRID_X):
            var p := _cell_center(Vector2i(x, y))
            var tile := Rect2(p - Vector2(CELL * 0.47, CELL * 0.38), Vector2(CELL * 0.94, CELL * 0.76))
            var shade := Color("#6a4b2c") if (x + y) % 2 == 0 else Color("#765333")
            draw_rect(tile, shade, true)
            draw_rect(tile, Color("#9b7548"), false, 1.0)

    for cell in spice:
        var p := _cell_center(cell)
        draw_circle(p, 15, Color("#f0a52e"))
        draw_circle(p, 7, Color("#ffe39a"))

    var up := _cell_center(unit_cell)
    if selected:
        draw_arc(up, 27, 0, TAU, 48, Color("#ff453f"), 4.0)
    draw_colored_polygon(PackedVector2Array([
        up + Vector2(0, -23), up + Vector2(19, 16),
        up + Vector2(0, 9), up + Vector2(-19, 16)
    ]), Color("#d9dedb"))
    draw_circle(up + Vector2(0, -3), 6, Color("#d34a42"))

    _draw_button(MOVE_BUTTON, "SELECT / MOVE", Color("#7d3029"))
    _draw_button(BUILD_BUTTON, "BUILD SCOUT  -  50", Color("#315b50"))
    draw_string(ThemeDB.fallback_font, Vector2(25, 713), "Prototype build • Offline • Touch controls", HORIZONTAL_ALIGNMENT_LEFT, -1, 14, Color("#9d9588"))

func _draw_button(rect: Rect2, label: String, color: Color) -> void:
    draw_rect(rect, color, true)
    draw_rect(rect, Color("#e6d3ad"), false, 2.0)
    draw_string(ThemeDB.fallback_font, rect.position + Vector2(12, 42), label, HORIZONTAL_ALIGNMENT_LEFT, rect.size.x - 20, 19, Color.WHITE)

func _cell_center(cell: Vector2i) -> Vector2:
    return ORIGIN + Vector2(cell.x * CELL, cell.y * CELL)

func _input(event: InputEvent) -> void:
    var point := Vector2.ZERO
    var pressed := false
    if event is InputEventScreenTouch and event.pressed:
        point = event.position
        pressed = true
    elif event is InputEventMouseButton and event.pressed and event.button_index == MOUSE_BUTTON_LEFT:
        point = event.position
        pressed = true
    if not pressed:
        return

    if MOVE_BUTTON.has_point(point):
        selected = true
        message = "Unit selected. Tap a destination tile."
        queue_redraw()
        return
    if BUILD_BUTTON.has_point(point):
        _build_scout()
        return

    var cell := Vector2i(roundi((point.x - ORIGIN.x) / CELL), roundi((point.y - ORIGIN.y) / CELL))
    if cell.x < 0 or cell.x >= GRID_X or cell.y < 0 or cell.y >= GRID_Y:
        return
    if not selected:
        if cell == unit_cell:
            selected = true
            message = "Unit selected."
        queue_redraw()
        return

    unit_cell = cell
    moves_left += 1
    if spice.has(cell):
        spice.erase(cell)
        credits += 25
        message = "Spice collected! +25 credits."
    else:
        message = "Scout moved."
    queue_redraw()

func _build_scout() -> void:
    if credits < 50:
        message = "Not enough credits. Collect spice first."
    else:
        credits -= 50
        message = "Scout unit assembled. More units coming soon."
    queue_redraw()
