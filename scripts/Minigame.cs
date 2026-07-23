using Godot;

/// <summary>
/// Minijuego del parabrisas (primera persona). La mugre es una Image dinamica
/// de baja resolucion mostrada en un TextureRect escalado.
/// Mecanica en dos pasos, como en la vida real: primero la Botella moja la
/// mugre (la oscurece) y luego el Jalador borra SOLO lo mojado (alpha 0),
/// revelando el vidrio limpio de abajo. El estado mojado vive en un array de
/// bytes aparte (fuente de verdad), no se adivina por el color del pixel.
/// Corre con ProcessMode = WhenPaused: la calle se congela mientras trabajas.
/// </summary>
public partial class Minigame : CanvasLayer
{
	public enum Tool { Botella, Jalador }

	/// Se emite cuando el vidrio quedo limpio y ya paso el mensajito de exito.
	[Signal] public delegate void WashCompletedEventHandler();

	// Resolucion interna de la capa de mugre. Baja a proposito: actualizar
	// la textura y contar pixeles sale casi gratis, y escalada no se nota.
	private const int MaskWidth = 200;
	private const int MaskHeight = 230;

	[Export] public float BrushRadius = 30f; // radio de la herramienta en pixeles de pantalla
	[Export(PropertyHint.Range, "0,1")] public float WinPercent = 0.95f;
	[Export] public float CloseDelay = 1.2f; // para que se aprecie el ¡TERMINADO!
	[Export(PropertyHint.Range, "0,1")] public float WetDarken = 0.62f; // cuanto se oscurece la mugre mojada

	public Tool CurrentTool { get; private set; } = Tool.Botella;
	public float CleanPercent => (float)_cleanedPixels / _totalPixels;
	public float WetPercent => (float)_wetPixels / _totalPixels;

	private Image _dirtImage;
	private ImageTexture _dirtTexture;
	private byte[] _wet; // 1 = pixel mojado (indice y * MaskWidth + x)
	private TextureRect _dirtRect;
	private Label _progressLabel;
	private Label _instruccionLabel;
	private Label _doneLabel;
	private Control _botonBotella;
	private Control _botonJalador;
	private Control _cursorBotella;
	private Control _cursorJalador;
	private int _totalPixels;
	private int _cleanedPixels;
	private int _wetPixels;
	private bool _scrubbing;
	private bool _finished;
	private bool _textureDirty;
	private Vector2 _lastScrub;

	public override void _Ready()
	{
		_dirtRect = GetNode<TextureRect>("Mugre");
		_progressLabel = GetNode<Label>("ProgressLabel");
		_instruccionLabel = GetNode<Label>("InstruccionLabel");
		_doneLabel = GetNode<Label>("DoneLabel");
		_botonBotella = GetNode<Control>("BotonBotella");
		_botonJalador = GetNode<Control>("BotonJalador");
		_cursorBotella = GetNode<Control>("CursorBotella");
		_cursorJalador = GetNode<Control>("CursorJalador");

		_botonBotella.GuiInput += ev => OnToolButton(ev, Tool.Botella);
		_botonJalador.GuiInput += ev => OnToolButton(ev, Tool.Jalador);

		_totalPixels = MaskWidth * MaskHeight;
		_wet = new byte[_totalPixels];
		_dirtImage = Image.CreateEmpty(MaskWidth, MaskHeight, false, Image.Format.Rgba8);

		// Mugre cafe con ruidito por pixel para que no se vea plana.
		for (int y = 0; y < MaskHeight; y++)
		{
			for (int x = 0; x < MaskWidth; x++)
			{
				float n = GD.Randf() * 0.12f;
				_dirtImage.SetPixel(x, y, new Color(0.38f + n, 0.33f + n, 0.26f + n, 0.95f));
			}
		}

		_dirtTexture = ImageTexture.CreateFromImage(_dirtImage);
		_dirtRect.Texture = _dirtTexture;

		SelectTool(Tool.Botella); // primero el agua, como debe ser
	}

	public override void _ExitTree()
	{
		// Nunca dejar al jugador sin cursor al cerrar el minijuego.
		Input.MouseMode = Input.MouseModeEnum.Visible;
	}

	private void OnToolButton(InputEvent ev, Tool tool)
	{
		if (ev is InputEventMouseButton mb && mb.Pressed && mb.ButtonIndex == MouseButton.Left)
			SelectTool(tool);
	}

	/// <summary>Cambia la herramienta activa (tambien con las teclas 1 y 2).</summary>
	public void SelectTool(Tool tool)
	{
		CurrentTool = tool;
		bool botella = tool == Tool.Botella;

		_instruccionLabel.Text = botella
			? "Rocia el agua sobre la mugre (tecla 2: jalador)"
			: "Talla con el jalador donde ya mojaste (tecla 1: agua)";

		// El boton activo a todo color, el otro apagadito.
		_botonBotella.Modulate = botella ? Colors.White : new Color(1, 1, 1, 0.45f);
		_botonJalador.Modulate = botella ? new Color(1, 1, 1, 0.45f) : Colors.White;
	}

	public override void _Input(InputEvent @event)
	{
		if (_finished)
			return;

		if (@event is InputEventKey key && key.Pressed)
		{
			if (key.Keycode == Key.Key1) SelectTool(Tool.Botella);
			if (key.Keycode == Key.Key2) SelectTool(Tool.Jalador);
		}
		else if (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left)
		{
			_scrubbing = mb.Pressed;
			if (_scrubbing)
			{
				_lastScrub = mb.Position;
				ScrubAt(mb.Position);
			}
		}
		else if (@event is InputEventMouseMotion mm && _scrubbing)
		{
			// Rellenar el trayecto para que no queden huecos al mover rapido.
			float step = BrushRadius * 0.5f;
			Vector2 from = _lastScrub;
			Vector2 to = mm.Position;
			float length = from.DistanceTo(to);
			for (float d = step; d < length; d += step)
				ScrubAt(from.Lerp(to, d / length));
			ScrubAt(to);
			_lastScrub = to;
		}
	}

	/// <summary>
	/// Aplica la herramienta activa en esa posicion de pantalla. Publico para
	/// poder dispararlo tambien desde touch o pruebas automatizadas.
	/// </summary>
	public void ScrubAt(Vector2 screenPos)
	{
		if (_finished)
			return;

		Vector2 local = screenPos - _dirtRect.GlobalPosition;
		Vector2 scale = new(MaskWidth / _dirtRect.Size.X, MaskHeight / _dirtRect.Size.Y);
		Vector2 center = local * scale;
		// El jalador mejorado de la tiendita limpia mas ancho.
		float brush = BrushRadius;
		if (CurrentTool == Tool.Jalador && GameManager.Instance != null)
			brush += GameManager.Instance.AumentoRadioLimpieza;
		float radius = brush * scale.X;

		int x0 = Mathf.Max(0, (int)(center.X - radius));
		int x1 = Mathf.Min(MaskWidth - 1, (int)(center.X + radius));
		int y0 = Mathf.Max(0, (int)(center.Y - radius));
		int y1 = Mathf.Min(MaskHeight - 1, (int)(center.Y + radius));
		float r2 = radius * radius;
		bool changed = false;

		for (int y = y0; y <= y1; y++)
		{
			for (int x = x0; x <= x1; x++)
			{
				float dx = x - center.X;
				float dy = y - center.Y;
				if (dx * dx + dy * dy > r2)
					continue;

				int idx = y * MaskWidth + x;
				Color px = _dirtImage.GetPixel(x, y);
				if (px.A <= 0f)
					continue; // ese ya esta limpio

				if (CurrentTool == Tool.Botella)
				{
					if (_wet[idx] != 0)
						continue; // ya estaba mojado
					_wet[idx] = 1;
					_wetPixels++;
					// Mojado = mas oscuro. Solo efecto visual; el estado real
					// vive en _wet.
					_dirtImage.SetPixel(x, y, new Color(px.R * WetDarken, px.G * WetDarken, px.B * WetDarken, px.A));
					changed = true;
				}
				else // Jalador
				{
					if (_wet[idx] == 0)
						continue; // seco: el hule no agarra la mugre
					_dirtImage.SetPixel(x, y, Colors.Transparent);
					_cleanedPixels++;
					changed = true;
				}
			}
		}

		if (changed)
			_textureDirty = true;
	}

	public override void _Process(double delta)
	{
		// Cursor: sobre el vidrio se esconde el del sistema y la herramienta
		// activa sigue al mouse; fuera del vidrio, cursor normal.
		Vector2 mouse = GetViewport().GetMousePosition();
		bool overGlass = !_finished && _dirtRect.GetGlobalRect().HasPoint(mouse);

		Input.MouseMode = overGlass ? Input.MouseModeEnum.Hidden : Input.MouseModeEnum.Visible;
		_cursorBotella.Visible = overGlass && CurrentTool == Tool.Botella;
		_cursorJalador.Visible = overGlass && CurrentTool == Tool.Jalador;
		if (overGlass)
		{
			_cursorBotella.Position = mouse;
			_cursorJalador.Position = mouse;
		}

		// Subir la textura a GPU una sola vez por frame, aunque haya
		// habido muchas pasadas de herramienta.
		if (_textureDirty)
		{
			_dirtTexture.Update(_dirtImage);
			_progressLabel.Text = $"Limpio: {Mathf.FloorToInt(CleanPercent * 100f)}%";
			_textureDirty = false;
		}

		if (!_finished && CleanPercent >= WinPercent)
		{
			_finished = true;
			_doneLabel.Visible = true;
			// SceneTreeTimer corre aunque el arbol este pausado.
			GetTree().CreateTimer(CloseDelay).Timeout += () => EmitSignal(SignalName.WashCompleted);
		}
	}
}
