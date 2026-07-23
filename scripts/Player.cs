using Godot;

/// <summary>
/// El limpiaparabrisas. Dummy art: un rectangulo amarillo con gorra roja.
/// Se mueve en 4 direcciones con WASD o flechas.
/// </summary>
public partial class Player : CharacterBody2D
{
	[Export] public float MoveSpeed = 250f;

	private Vector2 _screenSize;

	public override void _Ready()
	{
		_screenSize = GetViewportRect().Size;
	}

	public override void _PhysicsProcess(double delta)
	{
		// GetVector ya normaliza: en diagonal no vas mas rapido.
		Vector2 direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
		// La cocona del GameManager te pone las pilas.
		float mult = GameManager.Instance?.MultiplicadorVelocidad ?? 1f;
		Velocity = direction * MoveSpeed * mult;
		MoveAndSlide();

		// Que no se salga de la pantalla (los carros son Area2D, no lo bloquean).
		Position = new Vector2(
			Mathf.Clamp(Position.X, 16f, _screenSize.X - 16f),
			Mathf.Clamp(Position.Y, 24f, _screenSize.Y - 24f)
		);
	}
}
