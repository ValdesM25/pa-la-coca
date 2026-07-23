using Godot;

/// <summary>
/// Estado del semaforo que marca el ritmo del juego:
/// Verde = descanso/compras (los carros se van),
/// Amarillo = transicion (van frenando),
/// Rojo = ventana de trabajo (carros formados, a chambear).
/// </summary>
public enum LightState
{
	Verde,
	Amarillo,
	Rojo,
}

/// <summary>
/// Gestor del Periferico: maquina de estados del semaforo,
/// spawner de trafico por fase y UI del semaforo.
/// </summary>
public partial class Main : Node2D
{
	/// Aviso a los carros (y a quien le interese) de que cambio la luz.
	[Signal] public delegate void LightChangedEventHandler(int newState);

	[Export] public PackedScene CarScene;
	[Export] public PackedScene MinigameScene;
	[Export] public PackedScene ShopUiScene;

	// Duracion de cada fase, en segundos.
	[Export] public float GreenTime = 10f;
	[Export] public float YellowTime = 3f;
	[Export] public float RedTime = 15f;

	// Ritmo de spawn por fase: en rojo se llena la pantalla, en verde casi nada.
	[Export] public float SpawnIntervalRed = 0.6f;
	[Export] public float SpawnIntervalYellow = 1.0f;
	[Export] public float SpawnIntervalGreen = 2.5f;

	public LightState Light { get; private set; } = LightState.Verde;

	// Centros de los 4 carriles. La avenida ocupa de x=60 a x=420 (480 de ancho total).
	private static readonly float[] Lanes = { 105f, 195f, 285f, 375f };

	private float _phaseTimeLeft;
	private Car _currentClient;
	private Minigame _minigame;
	private ShopUI _shop;
	private Label _moneyLabel;
	private Node2D _cars;
	private Timer _spawnTimer;
	private ColorRect _lightBar;
	private Label _lightLabel;

	public override void _Ready()
	{
		_cars = GetNode<Node2D>("Cars");
		_spawnTimer = GetNode<Timer>("SpawnTimer");
		_lightBar = GetNode<ColorRect>("UI/LightBar");
		_lightLabel = GetNode<Label>("UI/LightLabel");
		_moneyLabel = GetNode<Label>("UI/MoneyLabel");

		GetNode<ShopArea>("ShopArea").OpenShopRequested += OnOpenShopRequested;
		GameManager.Instance.MoneyChanged += OnMoneyChanged;
		OnMoneyChanged(GameManager.Instance.Dinero);

		_spawnTimer.Timeout += SpawnCar;
		_spawnTimer.Start();
		SetLight(LightState.Verde);
	}

	public override void _Process(double delta)
	{
		// El tiempo de fase se lleva aqui (y no en otro Timer) para poder
		// mostrar la cuenta regresiva en la UI sin nodos extra.
		_phaseTimeLeft -= (float)delta;
		if (_phaseTimeLeft <= 0f)
		{
			SetLight(Light switch
			{
				LightState.Verde => LightState.Amarillo,
				LightState.Amarillo => LightState.Rojo,
				_ => LightState.Verde,
			});
		}
		UpdateLightUi();
	}

	private void SetLight(LightState state)
	{
		Light = state;
		_phaseTimeLeft = state switch
		{
			LightState.Verde => GreenTime,
			LightState.Amarillo => YellowTime,
			_ => RedTime,
		};
		_spawnTimer.WaitTime = state switch
		{
			LightState.Verde => SpawnIntervalGreen,
			LightState.Amarillo => SpawnIntervalYellow,
			_ => SpawnIntervalRed,
		};
		EmitSignal(SignalName.LightChanged, (int)state);
	}

	private void UpdateLightUi()
	{
		int seconds = Mathf.CeilToInt(_phaseTimeLeft);
		switch (Light)
		{
			case LightState.Verde:
				_lightBar.Color = new Color(0.15f, 0.7f, 0.3f);
				_lightLabel.Text = $"VERDE - descansa o compra ({seconds}s)";
				break;
			case LightState.Amarillo:
				_lightBar.Color = new Color(0.95f, 0.75f, 0.15f);
				_lightLabel.Text = $"AMARILLO - ahi vienen... ({seconds}s)";
				break;
			default:
				_lightBar.Color = new Color(0.8f, 0.15f, 0.15f);
				_lightLabel.Text = $"ROJO - ¡a chambear! ({seconds}s)";
				break;
		}
	}

	private void SpawnCar()
	{
		int laneIndex = (int)(GD.Randi() % (uint)Lanes.Length);
		float laneX = Lanes[laneIndex];

		// Si en ese carril apenas va entrando otro carro, este tick no spawnea.
		foreach (Node child in _cars.GetChildren())
		{
			if (child is Car other && Mathf.IsEqualApprox(other.Position.X, laneX) && other.Position.Y < 60f)
				return;
		}

		var car = CarScene.Instantiate<Car>();
		car.Position = new Vector2(laneX, -40f);
		car.ApplyLight(Light);              // nace sabiendo como esta la luz
		LightChanged += car.OnLightChanged; // y se entera de los cambios
		car.PlayerAtWindow += OnPlayerAtWindow;
		_cars.AddChild(car);
	}

	private void OnPlayerAtWindow(Car car)
	{
		if (_minigame != null)
			return; // ya hay una lavada en curso

		_currentClient = car;
		_minigame = MinigameScene.Instantiate<Minigame>();
		_minigame.WashCompleted += OnWashCompleted;

		// Congelar la calle completa (semaforo, carros, jugador); el minijuego
		// tiene ProcessMode = WhenPaused, asi que el es el unico que sigue vivo.
		GetTree().Paused = true;
		AddChild(_minigame);
	}

	private void OnWashCompleted()
	{
		_minigame.QueueFree();
		_minigame = null;
		GetTree().Paused = false;

		// La paga: entre 15 y 30 varos.
		int pago = 15 + (int)(GD.Randi() % 16);
		GameManager.Instance.AddMoney(pago);
		if (_currentClient != null)
			SpawnFloatingText($"+${pago}", _currentClient.Position);

		_currentClient?.FinishWash();
		_currentClient = null;
	}

	private void OnMoneyChanged(int dinero)
	{
		_moneyLabel.Text = $"$ {dinero}";
	}

	/// Letrerito que sube y se desvanece (la paga sobre el carro lavado).
	private void SpawnFloatingText(string text, Vector2 pos)
	{
		var label = new Label { Text = text, Position = pos + new Vector2(-30f, -55f) };
		label.AddThemeColorOverride("font_color", new Color(0.4f, 1f, 0.4f));
		label.AddThemeColorOverride("font_outline_color", Colors.Black);
		label.AddThemeConstantOverride("outline_size", 5);
		label.AddThemeFontSizeOverride("font_size", 20);
		AddChild(label);

		var tween = CreateTween().SetParallel();
		tween.TweenProperty(label, "position:y", label.Position.Y - 45f, 1.2f);
		tween.TweenProperty(label, "modulate:a", 0f, 1.2f);
		tween.Chain().TweenCallback(Callable.From(label.QueueFree));
	}

	private void OnOpenShopRequested()
	{
		if (_shop != null || _minigame != null)
			return;

		_shop = ShopUiScene.Instantiate<ShopUI>();
		_shop.Closed += OnShopClosed;
		GetTree().Paused = true;
		AddChild(_shop);
	}

	private void OnShopClosed()
	{
		_shop.QueueFree();
		_shop = null;
		GetTree().Paused = false;
	}
}
