using Godot;

/// <summary>
/// Gestor de trafico del Periferico. Con un Timer spawnea carros
/// en 4 carriles y los deja avanzar hacia abajo.
/// </summary>
public partial class Main : Node2D
{
	[Export] public PackedScene CarScene;
	[Export] public float SpawnInterval = 1.1f;

	// Centros de los 4 carriles. La avenida ocupa de x=60 a x=420 (480 de ancho total).
	private static readonly float[] Lanes = { 105f, 195f, 285f, 375f };

	private Node2D _cars;
	private Timer _spawnTimer;

	public override void _Ready()
	{
		_cars = GetNode<Node2D>("Cars");
		_spawnTimer = GetNode<Timer>("SpawnTimer");
		_spawnTimer.WaitTime = SpawnInterval;
		_spawnTimer.Timeout += SpawnCar;
		_spawnTimer.Start();
	}

	private void SpawnCar()
	{
		int laneIndex = (int)(GD.Randi() % (uint)Lanes.Length);
		float laneX = Lanes[laneIndex];

		// Si en ese carril apenas va entrando otro carro, este tick no spawnea
		// (evita que nazcan encimados).
		foreach (Node child in _cars.GetChildren())
		{
			if (child is Car other && Mathf.IsEqualApprox(other.Position.X, laneX) && other.Position.Y < 60f)
				return;
		}

		var car = CarScene.Instantiate<Car>();
		car.Position = new Vector2(laneX, -40f);
		car.Speed = (float)GD.RandRange(160.0, 280.0);
		car.PlayerAtWindow += OnPlayerAtWindow;
		_cars.AddChild(car);
	}

	private void OnPlayerAtWindow(Car car)
	{
		// Gancho para el Sprint 2: aqui ira la transicion a la pantalla
		// del parabrisas (el minijuego de limpiar con el mouse).
		GD.Print($"[Main] Transicion pendiente al minijuego. Carro en {car.Position}");
	}
}
