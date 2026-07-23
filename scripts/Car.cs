using Godot;

/// <summary>
/// Un carrito del Periferico. Dummy art: circulo de color dibujado en _Draw.
/// Baja en linea recta; algunos se detienen un rato (trafico pesado) y,
/// de esos, algunos quieren que les laven el vidrio.
/// El Area2D detecta cuando el jugador se acerca.
/// </summary>
public partial class Car : Area2D
{
	/// Se emite cuando el jugador llega a un carro detenido que si quiere lavada.
	/// En el Sprint 2 esto disparara la transicion al minijuego del parabrisas.
	[Signal] public delegate void PlayerAtWindowEventHandler(Car car);

	[Export] public float Speed = 200f;
	[Export(PropertyHint.Range, "0,1")] public float StopChance = 0.4f;
	[Export(PropertyHint.Range, "0,1")] public float WashChance = 0.5f;
	[Export] public float Radius = 22f;

	/// El conductor quiere que le laven el vidrio (se decide al azar al spawnear).
	public bool WantsWash { get; private set; }
	public bool IsStopped { get; private set; }

	private bool _willStop;      // este carro se va a detener en algun punto
	private float _stopY;        // en que altura de la pantalla se detiene
	private float _stopTimeLeft; // cuanto tiempo se queda parado
	private Color _bodyColor;
	private Label _washLabel;

	public override void _Ready()
	{
		// Tirar los dados de este carro.
		_willStop = GD.Randf() < StopChance;
		_stopY = (float)GD.RandRange(160.0, 640.0);
		_stopTimeLeft = (float)GD.RandRange(5.0, 10.0);
		WantsWash = GD.Randf() < WashChance;
		_bodyColor = Color.FromHsv(GD.Randf(), 0.6f, 0.85f);

		_washLabel = GetNode<Label>("WashLabel");
		_washLabel.Visible = false;

		BodyEntered += OnBodyEntered;
	}

	public override void _Process(double delta)
	{
		if (IsStopped)
		{
			// Semaforo mental del conductor: pasado un rato, arranca de nuevo.
			_stopTimeLeft -= (float)delta;
			if (_stopTimeLeft <= 0f)
			{
				IsStopped = false;
				_willStop = false; // ya no se vuelve a parar
				_washLabel.Visible = false;
			}
			return;
		}

		Position += Vector2.Down * Speed * (float)delta;

		if (_willStop && Position.Y >= _stopY)
		{
			IsStopped = true;
			// Solo los carros parados "anuncian" que quieren lavada.
			_washLabel.Visible = WantsWash;
		}

		// Salio de la pantalla: adios.
		if (Position.Y > 950f)
			QueueFree();
	}

	public override void _Draw()
	{
		// Carrito visto desde arriba: circulo de color + "parabrisas" celeste.
		DrawCircle(Vector2.Zero, Radius, _bodyColor);
		DrawCircle(new Vector2(0f, -Radius * 0.25f), Radius * 0.5f, new Color(0.75f, 0.9f, 1f));
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body is Player && IsStopped && WantsWash)
		{
			GD.Print("Cliente listo: este si quiere lavada.");
			EmitSignal(SignalName.PlayerAtWindow, this);
		}
	}
}
