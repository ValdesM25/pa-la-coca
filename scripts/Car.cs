using Godot;

/// <summary>
/// Un carrito del Periferico. Dummy art: circulo de color dibujado en _Draw.
/// Obedece el semaforo: en amarillo/rojo desacelera hasta la linea de alto
/// (o detras del carro de adelante, formando cola) y en verde acelera y se
/// larga por abajo. Solo se puede lavar en rojo, bien detenido.
/// </summary>
public partial class Car : Area2D
{
	/// Se emite cuando el jugador llega a un carro detenido que si quiere lavada.
	[Signal] public delegate void PlayerAtWindowEventHandler(Car car);

	[Export] public float CruiseSpeed = 220f;
	[Export] public float RushSpeed = 430f;  // luz verde: pelan gomas
	[Export] public float AccelRate = 320f;  // px/s^2
	[Export] public float BrakeRate = 280f;  // px/s^2
	[Export(PropertyHint.Range, "0,1")] public float WashChance = 0.5f;
	[Export] public float Radius = 22f;
	[Export] public float MinGap = 75f;      // distancia al carro de adelante
	[Export] public float StopLineY = 740f;  // la linea de alto del semaforo

	/// El conductor quiere que le laven el vidrio (se decide al azar al spawnear).
	public bool WantsWash { get; private set; }
	public float CurrentSpeed => _speed;
	public bool IsStopped => _speed < 1f;

	private float _speed;
	private LightState _light = LightState.Verde;
	private Color _bodyColor;
	private Label _washLabel;

	public override void _Ready()
	{
		WantsWash = GD.Randf() < WashChance;
		_bodyColor = Color.FromHsv(GD.Randf(), 0.6f, 0.85f);
		_speed = CruiseSpeed;

		_washLabel = GetNode<Label>("WashLabel");
		_washLabel.Visible = false;

		BodyEntered += OnBodyEntered;
	}

	/// Conectado a la senal LightChanged de Main (las senales pasan int).
	public void OnLightChanged(int newState) => ApplyLight((LightState)newState);

	public void ApplyLight(LightState state) => _light = state;

	public override void _Process(double delta)
	{
		float dt = (float)delta;
		float stopY = GetStopTargetY();

		if (float.IsPositiveInfinity(stopY))
		{
			// Via libre: acelerar (en verde, a fondo para salir de la pantalla).
			float cruise = _light == LightState.Verde ? RushSpeed : CruiseSpeed;
			_speed = Mathf.MoveToward(_speed, cruise, AccelRate * dt);
			Position += Vector2.Down * _speed * dt;
		}
		else
		{
			float distance = Mathf.Max(0f, stopY - Position.Y);
			// Curva de frenado: a esta distancia del alto, la fisica no permite
			// ir mas rapido que sqrt(2*frenado*distancia) o no alcanzas a parar.
			float maxByBrake = Mathf.Sqrt(2f * BrakeRate * distance);
			float target = Mathf.Min(CruiseSpeed, maxByBrake);
			float rate = target < _speed ? BrakeRate : AccelRate;
			_speed = Mathf.MoveToward(_speed, target, rate * dt);

			// Avanzar sin pasarse del punto de alto.
			Position += Vector2.Down * Mathf.Min(_speed * dt, distance);
		}

		// El letrero solo con el carro bien parado en luz roja.
		_washLabel.Visible = WantsWash && _light == LightState.Rojo && IsStopped;

		// Salio de la pantalla: adios.
		if (Position.Y > 950f)
			QueueFree();
	}

	/// A que altura debe detenerse este carro. Infinito = via libre.
	private float GetStopTargetY()
	{
		float target = float.PositiveInfinity;

		// El semaforo aplica si no esta en verde Y todavia no cruzamos la linea
		// (si ya la cruzaste cuando se puso el alto, sigues de largo).
		// El margen de 4px evita que un carro parado EXACTAMENTE en la linea
		// se crea que "ya cruzo" y arranque solo.
		if (_light != LightState.Verde && Position.Y <= StopLineY + 4f)
			target = StopLineY;

		// No pegarse al carro de adelante en el mismo carril.
		foreach (Node sibling in GetParent().GetChildren())
		{
			if (sibling is Car other && other != this
				&& Mathf.IsEqualApprox(other.Position.X, Position.X)
				&& other.Position.Y > Position.Y)
			{
				target = Mathf.Min(target, other.Position.Y - MinGap);
			}
		}
		return target;
	}

	public override void _Draw()
	{
		// Carrito visto desde arriba: circulo de color + "parabrisas" celeste.
		DrawCircle(Vector2.Zero, Radius, _bodyColor);
		DrawCircle(new Vector2(0f, -Radius * 0.25f), Radius * 0.5f, new Color(0.75f, 0.9f, 1f));
	}

	/// <summary>
	/// El vidrio quedo limpio: ya no pide lavada y da un empujoncito para
	/// avanzar; si el semaforo sigue en rojo, el solito vuelve a frenar.
	/// </summary>
	public void FinishWash()
	{
		WantsWash = false;
		_washLabel.Visible = false;
		_speed = Mathf.Max(_speed, 60f);
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body is Player && _light == LightState.Rojo && IsStopped && WantsWash)
		{
			GD.Print("Cliente listo: este si quiere lavada.");
			EmitSignal(SignalName.PlayerAtWindow, this);
		}
	}
}
