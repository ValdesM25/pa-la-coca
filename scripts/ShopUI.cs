using Godot;

/// <summary>
/// Menu modal de la tiendita. Corre con ProcessMode = WhenPaused (la calle
/// queda congelada). Compra mejoras contra GameManager y se cierra con el
/// boton o con Esc emitiendo Closed; Main se encarga de reanudar.
/// </summary>
public partial class ShopUI : CanvasLayer
{
	[Signal] public delegate void ClosedEventHandler();

	[Export] public int CostCocona = 50;
	[Export] public float CoconaBoost = 0.25f;
	[Export] public int CostJalador = 100;
	[Export] public int JaladorBoost = 8;

	private Label _saldoLabel;
	private Label _statsLabel;
	private Label _feedbackLabel;
	private Button _coconaButton;
	private Button _jaladorButton;
	private Button _closeButton;

	public override void _Ready()
	{
		_saldoLabel = GetNode<Label>("SaldoLabel");
		_statsLabel = GetNode<Label>("StatsLabel");
		_feedbackLabel = GetNode<Label>("FeedbackLabel");
		_coconaButton = GetNode<Button>("BuyCoconaButton");
		_jaladorButton = GetNode<Button>("BuyJaladorButton");
		_closeButton = GetNode<Button>("CloseButton");

		_coconaButton.Pressed += BuyCocona;
		_jaladorButton.Pressed += BuyJalador;
		_closeButton.Pressed += Close;

		Refresh("¿Que va a llevar, joven?");
	}

	public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("ui_cancel"))
			Close();
	}

	private void BuyCocona()
	{
		if (!GameManager.Instance.TrySpend(CostCocona))
		{
			Refresh("No te alcanza, primo");
			return;
		}
		GameManager.Instance.MultiplicadorVelocidad += CoconaBoost;
		Refresh("¡Cocona bien fria! Ya andas mas aguila");
	}

	private void BuyJalador()
	{
		if (!GameManager.Instance.TrySpend(CostJalador))
		{
			Refresh("No te alcanza, primo");
			return;
		}
		GameManager.Instance.AumentoRadioLimpieza += JaladorBoost;
		Refresh("Jalador profesional equipado");
	}

	private void Refresh(string feedback)
	{
		var gm = GameManager.Instance;
		_saldoLabel.Text = $"Traes: $ {gm.Dinero}";
		_statsLabel.Text = $"Velocidad x{gm.MultiplicadorVelocidad:0.00}  |  Radio jalador +{gm.AumentoRadioLimpieza}";
		_coconaButton.Disabled = gm.Dinero < CostCocona;
		_jaladorButton.Disabled = gm.Dinero < CostJalador;
		_feedbackLabel.Text = feedback;
	}

	private void Close() => EmitSignal(SignalName.Closed);
}
