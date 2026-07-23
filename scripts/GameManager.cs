using Godot;

/// <summary>
/// Singleton global (Autoload) con el estado del jugador: dinero y mejoras.
/// Registrado en project.godot bajo [autoload], por eso sobrevive a
/// cualquier cambio de escena. Acceso via GameManager.Instance.
/// </summary>
public partial class GameManager : Node
{
	/// Se emite cada vez que cambia el dinero (para HUD y tienda).
	[Signal] public delegate void MoneyChangedEventHandler(int dinero);

	public static GameManager Instance { get; private set; }

	/// Varos actuales. Se modifica solo con AddMoney/TrySpend para que
	/// la senal MoneyChanged nunca se quede sin emitir.
	public int Dinero { get; private set; } = 0;

	/// Multiplica la velocidad de movimiento del jugador (la cocona ayuda).
	public float MultiplicadorVelocidad = 1.0f;

	/// Pixeles extra de radio para el jalador del minijuego.
	public int AumentoRadioLimpieza = 0;

	public override void _EnterTree()
	{
		Instance = this;
	}

	public void AddMoney(int cantidad)
	{
		Dinero += cantidad;
		EmitSignal(SignalName.MoneyChanged, Dinero);
	}

	/// <summary>Intenta gastar; regresa false si no alcanza (y no descuenta).</summary>
	public bool TrySpend(int costo)
	{
		if (Dinero < costo)
			return false;
		Dinero -= costo;
		EmitSignal(SignalName.MoneyChanged, Dinero);
		return true;
	}
}
