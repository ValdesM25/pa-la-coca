# scenes/ — Las escenas de Godot

Aqui vive todo lo visual. Recordatorio: TODO es dummy art con nodos
nativos (ColorRect, circulos dibujados por codigo). Cero PNGs por ahora.

## Main.tscn — La calle (escena principal)

La que corre al darle Play. Arbol:

```
Main (Node2D, script=Main.cs)
├── Banqueta / Avenida / LineaCarril1-3 / LineaAlto  <- ColorRects del escenario
├── LetreroPeriferico   <- Label decorativo
├── Cars (Node2D)       <- aqui se instancian los carros al vuelo
├── SpawnTimer (Timer)  <- ritmo de spawn (Main.cs le cambia el WaitTime segun la luz)
├── ShopArea            <- instancia de ShopArea.tscn (la hielera, en la banqueta)
├── Player              <- instancia de Player.tscn
└── UI (CanvasLayer)
    ├── LightBar        <- barra superior que cambia de color con el semaforo
    ├── MoneyLabel      <- HUD de dinero ($ verde, arriba a la derecha)
    └── LightLabel      <- texto "ROJO - ¡a chambear! (12s)"
```

La linea de alto esta dibujada en y~772; los carros frenan en y=740
(export `StopLineY` de Car.cs).

## Player.tscn — El morro

```
Player (CharacterBody2D, script=Player.cs)
├── Cuerpo (ColorRect amarillo)
├── Gorra (ColorRect rojo)
└── CollisionShape2D (rect 28x40)
```

## Car.tscn — Los carritos

```
Car (Area2D, script=Car.cs)   <- Area2D para detectar al player, no lo bloquea
├── CollisionShape2D (circulo r=30)
└── WashLabel (Label "LAVAR")  <- solo visible parado en rojo y si quiere lavada
```

El circulo del carro NO es un nodo: lo dibuja Car.cs en `_Draw()` con
color aleatorio.

## Minigame.tscn — El parabrisas (primera persona)

Overlay que se abre encima de la calle (la calle queda pausada).

```
Minigame (CanvasLayer, layer=10, process_mode=WhenPaused, script=Minigame.cs)
├── Fondo               <- oscurece la calle
├── Marco / Vidrio      <- el vidrio LIMPIO es la capa de abajo
├── Conductor           <- bulto semitransparente
├── Mugre (TextureRect) <- la Image dinamica que tallas (se genera por codigo)
├── Tablero
├── BotonJalador / BotonBotella  <- Controls clickeables para elegir herramienta
├── ProgressLabel / InstruccionLabel / DoneLabel
└── CursorBotella / CursorJalador <- la herramienta que sigue al mouse
```

## ShopArea.tscn — La hielera

```
ShopArea (Area2D, script=ShopArea.cs)
├── CollisionShape2D (rect 80x70)
├── HieleraTapa / Hielera (ColorRects azules)
└── HintLabel "[Espacio] Tiendita"
```

## ShopUI.tscn — La tiendita

```
ShopUI (CanvasLayer, layer=12, process_mode=WhenPaused, script=ShopUI.cs)
├── Fondo / Panel
├── TitleLabel / SaldoLabel / StatsLabel / FeedbackLabel
├── BuyCoconaButton / BuyJaladorButton
└── CloseButton
```
