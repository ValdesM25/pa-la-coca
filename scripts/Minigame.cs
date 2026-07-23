using Godot;

/// <summary>
/// Minijuego del parabrisas (primera persona). La mugre es una Image dinamica
/// de baja resolucion mostrada en un TextureRect escalado; tallar con el mouse
/// pone pixeles transparentes (revelando el vidrio limpio de abajo) y el
/// conteo de pixeles borrados da el porcentaje de limpieza.
/// Corre con ProcessMode = WhenPaused: la calle se congela mientras tallas.
/// </summary>
public partial class Minigame : CanvasLayer
{
	/// Se emite cuando el vidrio quedo limpio y ya paso el mensajito de exito.
	[Signal] public delegate void WashCompletedEventHandler();

	// Resolucion interna de la capa de mugre. Baja a proposito: actualizar
	// la textura y contar pixeles sale casi gratis, y escalada no se nota.
	private const int MaskWidth = 200;
	private const int MaskHeight = 230;

	[Export] public float BrushRadius = 30f; // radio del "trapo" en pixeles de pantalla
	[Export(PropertyHint.Range, "0,1")] public float WinPercent = 0.9f;
	[Export] public float CloseDelay = 1.2f; // para que se aprecie el ¡TERMINADO!

	public float CleanPercent => (float)_cleanedPixels / _totalPixels;

	private Image _dirtImage;
	private ImageTexture _dirtTexture;
	private TextureRect _dirtRect;
	private Label _progressLabel;
	private Label _doneLabel;
	private int _totalPixels;
	private int _cleanedPixels;
	private bool _scrubbing;
	private bool _finished;
	private bool _textureDirty;
	private Vector2 _lastScrub;

	public override void _Ready()
	{
		_dirtRect = GetNode<TextureRect>("Mugre");
		_progressLabel = GetNode<Label>("ProgressLabel");
		_doneLabel = GetNode<Label>("DoneLabel");

		_totalPixels = MaskWidth * MaskHeight;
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
	}

	public override void _Input(InputEvent @event)
	{
		if (_finished)
			return;

		if (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left)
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
	/// Talla el trapo en esa posicion de pantalla. Publico para poder
	/// dispararlo tambien desde touch o pruebas automatizadas.
	/// </summary>
	public void ScrubAt(Vector2 screenPos)
	{
		if (_finished)
			return;

		Vector2 local = screenPos - _dirtRect.GlobalPosition;
		Vector2 scale = new(MaskWidth / _dirtRect.Size.X, MaskHeight / _dirtRect.Size.Y);
		Vector2 center = local * scale;
		float radius = BrushRadius * scale.X;

		int x0 = Mathf.Max(0, (int)(center.X - radius));
		int x1 = Mathf.Min(MaskWidth - 1, (int)(center.X + radius));
		int y0 = Mathf.Max(0, (int)(center.Y - radius));
		int y1 = Mathf.Min(MaskHeight - 1, (int)(center.Y + radius));
		float r2 = radius * radius;

		for (int y = y0; y <= y1; y++)
		{
			for (int x = x0; x <= x1; x++)
			{
				float dx = x - center.X;
				float dy = y - center.Y;
				if (dx * dx + dy * dy > r2)
					continue;
				if (_dirtImage.GetPixel(x, y).A <= 0f)
					continue; // ese ya estaba limpio
				_dirtImage.SetPixel(x, y, Colors.Transparent);
				_cleanedPixels++;
			}
		}
		_textureDirty = true;
	}

	public override void _Process(double delta)
	{
		// Subir la textura a GPU una sola vez por frame, aunque haya
		// habido muchas talladas.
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
