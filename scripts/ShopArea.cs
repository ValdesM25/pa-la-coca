using Godot;

/// <summary>
/// La hielera de la banqueta. Cuando el jugador esta encima y presiona
/// ui_accept (Espacio/Enter), pide abrir la tienda. Como este nodo se pausa
/// con el arbol, es imposible abrir la tienda durante el minijuego.
/// </summary>
public partial class ShopArea : Area2D
{
	[Signal] public delegate void OpenShopRequestedEventHandler();

	private bool _playerInside;
	private Label _hint;

	public override void _Ready()
	{
		_hint = GetNode<Label>("HintLabel");
		_hint.Visible = false;
		BodyEntered += body => TogglePlayer(body, true);
		BodyExited += body => TogglePlayer(body, false);
	}

	private void TogglePlayer(Node2D body, bool inside)
	{
		if (body is not Player)
			return;
		_playerInside = inside;
		_hint.Visible = inside;
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (_playerInside && @event.IsActionPressed("ui_accept"))
			EmitSignal(SignalName.OpenShopRequested);
	}
}
